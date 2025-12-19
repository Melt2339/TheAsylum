using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// 오브젝트 풀, 메모리 풀: 생성과 파괴는 부담이 되기에,
// 비활성화되면 찾아서 다시 활성화하는 식
public class ColorNodeManager : MonoBehaviour, Iinteractions
{
    private bool isStart; // 퍼즐 시작

    private int currentRound = 0;
    private int maxRound = 5;

    private ColorNode colorNode;
    private static ColorNodeManager m_instance = null;

    [SerializeField] private GameObject preColorManagerObj;

    private PhotonView pv;
    private bool isQuizMaster; // true: 출제자, false: 정답자
    private bool isSingleMode;
    public GameObject KeyToken;
    public static ColorNodeManager Instance
    {
        get { return m_instance; }
    }

    public bool IsStart
    {
        get { return isStart; }
    }
    public bool IsSingleMode { get{return isSingleMode; }}
    void Awake()
    {
        m_instance = this;
        colorNode = GameObject.FindObjectOfType<ColorNode>();
        pv = GetComponent<PhotonView>();
    }

    void OnPhotonPlayerDisconnected(PhotonPlayer other)
    {
        SwitchToSingleMode();
    }

    private void SwitchToSingleMode()
    {
        StopAllCoroutines(); // 현재 멀티 퍼즐 종료
        currentRound = 0;
        ResetPuzzle();

        isSingleMode = true;

        // 싱글 모드 활성화
        preColorManagerObj.SetActive(true);

        // 멀티 매니저 비활성화
        this.gameObject.SetActive(false);

        // 싱글 퍼즐 자동 시작
        var preManager = preColorManagerObj.GetComponent<preColorNodeManager>();
        preManager.PuzzleStart();
    }

    void Update()
    {
    }
    public void SetRole(bool master)
    {
        isQuizMaster = master;
       
        if (isQuizMaster)
        {
            // 출제자 : 1개의 랜덤색만 보여야 함
            colorNode.FindNode(true);   // 1개 노드만 활성화
            colorNode.FindNodes(false); // 3x3 비활성화
        }
        else
        {
            // 정답자 : 3x3만 보이도록
            colorNode.FindNodes(true);
            colorNode.FindNode(false); // 1개 랜덤색 숨기기
        }
    }

    public void CheckClicked(Color nodeColor)
    {
        if (PhotonNetwork.playerList.Length <= 1)
        {
            Debug.Log("싱글모드로 전환");
            SwitchToSingleMode();
            return;
        }
        // 첫번째 인자: 3*3 노드 중 하나의 색
        if (colorNode.saveColor == nodeColor)
        {
            Debug.Log("일치");
            pv.RPC("RPC_NextRound", PhotonTargets.All);
        }
        else
        {
            Debug.Log("불일치");
            pv.RPC("RPC_ResetPuzzle", PhotonTargets.All);
        }
    }

    [PunRPC]
    void RPC_NextRound()
    {
        StartCoroutine(NextRound(2f));
    }

    [PunRPC]
    void RPC_ResetPuzzle()
    {
        ResetPuzzle();
    }

    IEnumerator NextRound(float delay)
    {
        colorNode.FindNodes(false);
        yield return new WaitForSeconds(delay);

        currentRound++;

        if (currentRound >= maxRound)
            EndPuzzle();
        else
            yield return StartCoroutine(RunPattern());
    }

    void ResetPuzzle()
    {
        currentRound = 0;
       
        if (colorNode.m_node != null)
        colorNode.m_node.gameObject.SetActive(false);

        if (colorNode.m_nodeArr != null)
        {
            foreach (var node in colorNode.m_nodeArr)
            {
                node.gameObject.SetActive(false);
            }
        }
        StartCoroutine(RestartAfterDelay(0.5f));
    }

    IEnumerator RestartAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        PuzzleStart();
    }

    void PuzzleStart()
    {
        StartCoroutine(RunPattern());
    }

    IEnumerator RunPattern()
    {
         if (!this.gameObject.activeInHierarchy)
         {
              yield break; // 비활성 상태면 실행 중단
         }
        if (isQuizMaster)
        {
            Node quizNode = colorNode.FindNode(true); // 1개 랜덤 노드 활성화
          
            yield return new WaitForSeconds(1f);

            quizNode = colorNode.FindNode(false);
            Color targetColor = colorNode.saveColor;

            pv.RPC("RPC_SendQuizColor", PhotonTargets.Others, targetColor.r, targetColor.g, targetColor.b);

            // 3×3 비활성화
            colorNode.FindNodes(false);
        }
    }

    [PunRPC]
    void RPC_SendQuizColor(float r, float g, float b)
    {
        colorNode.saveColor = new Color(r, g, b);

        if (colorNode.m_node == null)
            colorNode.CreateOneNode(1);

        colorNode.m_node.MeshRen.material.color = colorNode.saveColor;
        colorNode.FindNode(false);
        colorNode.FindNodes(true);
    }

    void EndPuzzle()
    {
        KeyToken.SetActive(true);
        Destroy(colorNode.m_node.gameObject);

        foreach (var node in colorNode.m_nodeArr)
        {
            Destroy(node.gameObject);
            this.gameObject.SetActive(false);
        }
    }

    #region interaction

    public void OnHover()
    {
         if (PhotonNetwork.isMasterClient && PhotonNetwork.playerList.Length >= 2) //원격은 무시
        return; 
        if (Input.GetMouseButtonDown(0) && !isStart)
        {
            isStart = true;

            int playerCount = PhotonNetwork.playerList.Length;

            if (playerCount >= 2)
            {
                if (PhotonNetwork.isMasterClient)
                {
                    SetRole(false);
            
                }
                else
                {
                    SetRole(true);
                     StartCoroutine(RunPattern());
                }
            }
            else
            {
                SwitchToSingleMode();
            }
        }
    }

    public void OnHoverExit() { }

    public void Interactive(Transform player, Transform interaction, ref bool stopUpdate) { }

    #endregion
}