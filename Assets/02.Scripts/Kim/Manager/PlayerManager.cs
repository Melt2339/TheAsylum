using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance {get; private set; }
    private bool isSpectating = false;
    private Camera spectatorCamera; //관전 카메라
    public Canvas deathCanvas; //죽음캔버스
   
    public GameObject deathVideo; //죽음비디오
    
    public bool IsSpectatorEnding { get; private set; } = false;
  
    void Awake()
    {
        if(Instance == null)
        Instance = this;
    }

   
    public void DeadScene(Transform player)
    {
        PhotonPlayerCtrl playerCtrl = player.GetComponent<PhotonPlayerCtrl>(); //플레이어 스크립트컴포넌트 가져오기
        PhotonView playerPv = player.GetComponent<PhotonView>(); //PhotonView컴포넌트도 가져오기
        playerCtrl.StopController();  //플레이어 컨트롤 모두 끄기
        playerCtrl.OffCamera(); //플레이어 카메라 끄기
        ShowDeath(); //죽음비디오 활성화(자식에 카메라 존재)
        playerPv.RPC("DisablePlayer", PhotonTargets.AllBuffered);
        DeathLength();
    }

    public void DeathLength()
    {
       VideoPlayer v = deathVideo.GetComponent<VideoPlayer>();
        v.loopPointReached += VideoEnd;

    }

    void VideoEnd(VideoPlayer p)
    {
        deathVideo.SetActive(false);
        deathCanvas.gameObject.SetActive(true);
    }

    public void ShowDeath()
    {
        foreach (Canvas c in FindObjectsOfType<Canvas>())
            c.gameObject.SetActive(false);

        deathVideo.SetActive(true);
    }

    public void HideDeathUI()  //멀티플레어가 있을때
    {
        foreach(Canvas c in FindObjectsOfType<Canvas>())
        {
             c.gameObject.SetActive(true);
        }
        deathCanvas.gameObject.SetActive(false);
    }

    public void EnterSpectatorMode()
    {
        if (isSpectating) return;

        HideDeathUI(); //카메라달린 Death캔버스 비활성화. 
        var alivePlayer = FindObjectsOfType<PhotonPlayerCtrl>().Where
            (p => p.gameObject.activeInHierarchy && !p.GetComponent<PhotonView>().isMine)
            .ToList();

        if (alivePlayer.Count == 0)
        {
            SceneManager.LoadScene("Title");
            Cursor.lockState = CursorLockMode.None;
            return;
        }
        spectatorCamera = alivePlayer[0].playerCamera;

        PhotonPlayerCtrl target = alivePlayer[0];
        target.Spectate(target);
        isSpectating = true;
    }

    public void OnSpectatedTargetDead()
    {
        // 관전자 상태가 아니면 무시
        if (!isSpectating) return;

        // 관전 종료
        isSpectating = false;
        IsSpectatorEnding = true;

        // 관전자에게 Death UI만 띄우기
        ShowDeath();
    }

}
