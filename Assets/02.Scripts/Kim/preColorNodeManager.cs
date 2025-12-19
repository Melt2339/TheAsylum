using System.Collections;
using UnityEngine;

//오브젝트 풀, 메모리 풀: 생성과 파괴는 부담이되기에,
//비활성화되면 찾아서 다시 활성화하는식

public class preColorNodeManager : MonoBehaviour
{
    private bool isStart;
    private int currentRound = 0;
    private int maxRound = 5;

    private ColorNode colorNode;
    private static preColorNodeManager m_instance = null;
    public GameObject KeyToken;

    public static preColorNodeManager Instance
    {
        get { return m_instance; }
    }
    public bool IsStart { get { return isStart; } }

    void Awake()
    {
        m_instance = this;
        colorNode = GameObject.FindObjectOfType<ColorNode>();
    }
  
    void Update()
    {
    }
    public void PuzzleStart()
    {
        StartCoroutine(RunPattern());
    }

    IEnumerator RunPattern()
    {
        colorNode.FindNode(true);
        yield return new WaitForSeconds(1f); 
        colorNode.FindNode(false); //1초 지난 후 다시 비활성화
        yield return new WaitForSeconds(0.3f);
        colorNode.FindNodes(true);
        //Debug.Log("여기까지 탔다는건..클릭가능해야하는데");
    }

    public void CheckClicked(Color nodeColor) //첫번째인자: 3*3노드들중에 하나의 색
    {
        if(colorNode.saveColor == nodeColor)
        {
            Debug.Log("일치");
            StartCoroutine(NextRound(2f));
        }
        else
        {
            Debug.Log("불일치");
            ResetPuzzle();
        }
    }

    IEnumerator NextRound(float delay) //다음 라운드
    {
        colorNode.FindNodes(false);
        yield return new WaitForSeconds(delay);
        currentRound++;
        if(currentRound >= maxRound)
            EndPuzzle();
        else
            yield return StartCoroutine(RunPattern());
    }

    
    void ResetPuzzle() //틀리면 리셋
    {
        currentRound = 0;
        colorNode.m_node.gameObject.SetActive(false);
        foreach (var node in colorNode.m_nodeArr)
        {
            node.gameObject.SetActive(false);
        }
        StartCoroutine(RestartAfterDelay(0.5f));
    }

    IEnumerator RestartAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        PuzzleStart();
    }

    

    void EndPuzzle()
    {
        KeyToken.SetActive(true);
        Destroy(colorNode.m_node.gameObject);
        foreach(var node in colorNode.m_nodeArr)
        {
            Destroy(node.gameObject);
            this.gameObject.SetActive(false);
        }
    }
}