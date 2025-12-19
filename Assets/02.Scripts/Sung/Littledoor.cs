using UnityEngine;
using System.Collections;


[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(PhotonView))]
public class Littledoor : MonoBehaviour, Iinteractions
{
    bool isMoving;
    bool frontIsOpen;
    bool backIsOpen;

    [SerializeField] private AudioClip[] doorAudio;
    private AudioSource m_AudioSource;
    private PhotonView pv;

    float targetAngle = 100f;
    float speed = 105f;
    float rotatedAmount = 0f;
    int rotationDirection = 0;

    public bool isUnlocked = false; // 퍼즐 완료 시 true로 설정

    void Awake()
    {
        m_AudioSource = GetComponent<AudioSource>();
        pv = GetComponent<PhotonView>();
        enabled = false; // 퍼즐 전까지 상호작용 불가
    }

    public void OpenDoor()
    {
        enabled = true;      // 퍼즐 풀린 후 활성화
        isUnlocked = true;   // 상호작용 가능
        Debug.Log("문이 퍼즐 완료로 활성화됨!");
    }

    public void Interactive(Transform player, Transform door, ref bool stopUpdate)
    {
        if (!isUnlocked) return; // 퍼즐 풀리기 전엔 아무 동작도 안함

        // 로컬 플레이어만 입력 처리
        if (!pv.isMine) return;

        if (Input.GetMouseButtonDown(0) && !isMoving)
        {
            Vector3 doorForward = door.forward;
            Vector3 playerToDoor = (door.position - player.position).normalized;
            float dotProduct = Vector3.Dot(doorForward, playerToDoor);
            rotationDirection = (dotProduct >= 0) ? 1 : -1;

            pv.RPC("RPC_ToggleDoor", PhotonTargets.All, rotationDirection);
            stopUpdate = false;
        }
    }

    [PunRPC]
    void RPC_ToggleDoor(int dir)
    {
        if (isMoving) return;

        if (!frontIsOpen && !backIsOpen)
        {
            rotationDirection = dir;
            m_AudioSource.PlayOneShot(doorAudio[0]); // 열림 사운드
        }
        else
        {
            rotationDirection = (frontIsOpen) ? -1 : 1;
            m_AudioSource.PlayOneShot(doorAudio[1]); // 닫힘 사운드
        }

        rotatedAmount = 0f;
        isMoving = true;
        StartCoroutine(RotateDoor());
    }

    IEnumerator RotateDoor()
    {
        int rotateDir = rotationDirection;

        while (rotatedAmount < targetAngle)
        {
            float step = speed * Time.deltaTime * rotateDir;
            transform.Rotate(Vector3.up * step);
            rotatedAmount += Mathf.Abs(step);
            yield return null;
        }

        rotatedAmount = 0f;
        isMoving = false;

        // 상태 업데이트
        if (frontIsOpen || backIsOpen)
        {
            frontIsOpen = false;
            backIsOpen = false;
        }
        else
        {
            frontIsOpen = (rotateDir == 1);
            backIsOpen = (rotateDir == -1);
        }
    }

    public void OnHover() { }
    public void OnHoverExit() { }
}



























//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;


//[RequireComponent(typeof(AudioSource))]
//public class Littledoor : MonoBehaviour, Iinteractions
//{
//    bool getClickDown;
//    bool frontIsOpen;
//    bool backIsOpen;

//    [SerializeField] private AudioClip[] doorAudio;
//    private AudioSource m_AudioSource;
//    float targetAngle = 120f;
//    float speed = 105f;
//    int rotationDirection = 0;     // 1: 앞방향, -1: 뒤방향, 0: 없음
//    float rotatedAmount = 0f;      // 얼마나 회전했는지 추적

//    public bool isUnlocked = false; // 퍼즐 완료 시 true로 설정
//    private PhotonView pv;


//    private void Awake()
//    {
//        m_AudioSource = GetComponent<AudioSource>();
//        pv = GetComponent<PhotonView>();
//        //enabled = false; // 퍼즐 풀기 전에는 절대 활성화되지 않음
//    }

//    /*
//    private void Start()
//    {
//        m_AudioSource = GetComponent<AudioSource>();


//        // 퍼즐 전까지 잠긴 상태로 시작
//        if (!Application.isEditor)
//            enabled = false;

//    }
//    */

//    // 퍼즐에서 호출
//    public void OpenDoor()
//    {
//        if (pv != null)
//            pv.RPC("RPC_OpenDoor", PhotonTargets.All); // 모든 클라이언트 동기화
//        else
//            EnableDoor();
//    }

//    [PunRPC]
//    void RPC_OpenDoor()
//    {
//        EnableDoor();
//    }

//    void EnableDoor()
//    {
//        isUnlocked = true;
//        enabled = true;
//        Debug.Log("문 열림!");
//    }

//    public void Interactive(Transform player, Transform door, ref bool stopUpdate)
//    {

//        if (!isUnlocked) return; // 퍼즐이 풀리지 않으면 아무것도 안함

//        if (Input.GetMouseButtonDown(0))
//        {
//            getClickDown = true;

//            Vector3 doorForward = door.forward;
//            Vector3 playerToDoor = (door.position - player.position).normalized;
//            float dotProduct = Vector3.Dot(doorForward, playerToDoor);

//            rotationDirection = (dotProduct >= 0) ? 1 : -1; //앞이면 true. 1반환,  뒤이면 false. -1반환
//        }


//        if (!frontIsOpen && !backIsOpen && getClickDown)
//        {
//            float rotateStep = speed * Time.deltaTime * rotationDirection; //반환값이 1 혹은 -1.
//            door.Rotate(Vector3.up * rotateStep);
//            if (rotatedAmount == 0f)
//                m_AudioSource.PlayOneShot(doorAudio[0]);
//            rotatedAmount += Mathf.Abs(rotateStep);

//            if (rotatedAmount >= targetAngle)
//            {
//                rotatedAmount = 0f;
//                getClickDown = false; //이걸로인해 문은 더이상 움직이지않음

//                if (rotationDirection == 1)
//                    frontIsOpen = true;
//                else
//                    backIsOpen = true;

//                rotationDirection = 0;
//                stopUpdate = false; //매프레임 지속중인 인터페이스함수호출 중단
//            }
//        }


//        if ((frontIsOpen || backIsOpen) && getClickDown)
//        {
//            int closeDirection = frontIsOpen ? -1 : 1;
//            float rotateStep = speed * Time.deltaTime * closeDirection;
//            door.Rotate(Vector3.up * rotateStep);
//            if (rotatedAmount == 0f)
//                m_AudioSource.PlayOneShot(doorAudio[1]);
//            rotatedAmount += Mathf.Abs(rotateStep);

//            if (rotatedAmount >= targetAngle)
//            {
//                rotatedAmount = 0f;
//                getClickDown = false;
//                frontIsOpen = false;
//                backIsOpen = false;
//                rotationDirection = 0;

//                stopUpdate = false;
//            }
//        }
//    }

//    public void OnHover()
//    {

//    }
//    public void OnHoverExit()
//    {

//    }
//}
