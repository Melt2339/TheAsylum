using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(PhotonView))]
public class Door : MonoBehaviour, Iinteractions, IPunObservable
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

    Quaternion targetRotation;
    Quaternion initialRotation;

    void Start()
    {
        m_AudioSource = GetComponent<AudioSource>();
        pv = GetComponent<PhotonView>();
        initialRotation = transform.rotation;
        targetRotation = transform.rotation;
    }

    public void Interactive(Transform player, Transform door, ref bool stopUpdate)
    {
        // 상호작용 입력은 로컬만
        if (!PhotonNetwork.isMasterClient && !pv.isMine)
            return;

        if (Input.GetMouseButtonDown(0) && !isMoving)
        {
            Vector3 doorForward = door.forward;
            Vector3 playerToDoor = (door.position - player.position).normalized;
            float dotProduct = Vector3.Dot(doorForward, playerToDoor);
            rotationDirection = (dotProduct >= 0) ? 1 : -1;

            pv.RPC("RPC_ToggleDoor", PhotonTargets.All, rotationDirection);
            stopUpdate = false; // 한 번만 호출되게
        }
    }

    [PunRPC]
    void RPC_ToggleDoor(int dir)
    {
        if (isMoving) return;

        if (!frontIsOpen && !backIsOpen)
        {
            // 문이 닫혀있으면 플레이어 기준으로 열림
            rotationDirection = dir;
            if(pv.isMine)
            m_AudioSource.PlayOneShot(doorAudio[0]); // 열림 사운드
        }
        else
        {
            // 문이 열려있으면 닫힘, 항상 열렸던 방향 반대로
            rotationDirection = (frontIsOpen) ? -1 : 1;
             if(pv.isMine)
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
        if (frontIsOpen || backIsOpen) // 닫힘
        {
            frontIsOpen = false;
            backIsOpen = false;
        }
        else // 열림
        {
            frontIsOpen = (rotateDir == 1);
            backIsOpen = (rotateDir == -1);
        }
    }
    public void OnHover() { }
    public void OnHoverExit() { }

    // 동기화용 (보정용)
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.isWriting)
        {
            stream.SendNext(transform.rotation);
            stream.SendNext(frontIsOpen);
            stream.SendNext(backIsOpen);
        }
        else
        {
            transform.rotation = (Quaternion)stream.ReceiveNext();
            frontIsOpen = (bool)stream.ReceiveNext();
            backIsOpen = (bool)stream.ReceiveNext();
        }
    }
}