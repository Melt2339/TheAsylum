
using FollowCamera;
using System.Collections;
using System.Linq;
using UnityEngine;


[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
public class PhotonPlayerCtrl : MonoBehaviour
{
    [Header("걷는 속도")]  [SerializeField] private float m_WalkSpeed;
    [Header("걷기 사운드")][SerializeField] private AudioClip[] m_FootstepSound;
    [Header("왼발 오른발")][SerializeField] private bool flip;
    public Camera playerCamera;
    [HideInInspector] public MouseMove mouseMove;
    [SerializeField] private Light flashLight;
    private bool canLook = true;
  
    private Animator anim;
    private float anim_Walk; 
    private Vector3 m_MoveDir = Vector3.zero;
    private Vector3 m_Input;
    private Camera m_Camera;
    private const float gravity = 10f;
    private CharacterController controller;
    private AudioSource m_AudioSource;

    /// /////////포톤 추가///////////
    private Transform myTr;
    PhotonView pv = null;
  
    //위치 정보를 송수신할 때 사용할 변수 선언 및 초기값 설정 
    Vector3 currPos = Vector3.zero;
    Quaternion currRot = Quaternion.identity;


    private float stepTimer = 0f;
    public float WalkSpeed {get{return m_WalkSpeed;}  set{m_WalkSpeed = value ;} }
    public MouseMove MouseMove{get{return mouseMove; } }
   
    void Awake()
    { 
         anim = GetComponent<Animator>();
         controller = GetComponent<CharacterController>();
         m_AudioSource = GetComponent<AudioSource>();
        //포톤 추가//
        myTr = GetComponent<Transform>();

        pv = GetComponent<PhotonView>();
        //PhotonView Observed Components 속성에 PlayerCtrl(현재) 스크립트 Component를 연결
        pv.ObservedComponents[0] = this;
        //데이타 전송 타입을 설정
        pv.synchronization = ViewSynchronization.UnreliableOnChange;

        currPos = myTr.position;
        currRot = myTr.rotation;

    }
    void Start()
    {
        if (pv.isMine)
        {
             foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>())
                r.enabled = false;
             
             playerCamera.enabled = true;
             playerCamera.gameObject.SetActive(true);
             m_Camera = playerCamera;
             mouseMove.CursorInit();  
             mouseMove.Init(transform, playerCamera.transform);
            flashLight.enabled = true;
        }
        else
        {
             playerCamera.enabled = false;
            flashLight.enabled = false;
        }

         RegisterToAllAngels();
        Invoke(nameof(RegisterToAllAngels), 0.1f);
    }

    void Update()
    {
        if (pv.isMine)
        { 
            if (controller.isGrounded)
            {
                GetInput();
                Vector3 desireMove = (transform.forward * m_Input.y) + (transform.right * m_Input.x);
                m_MoveDir.x = desireMove.x * WalkSpeed;
                m_MoveDir.z = desireMove.z * WalkSpeed;
            }
            else
                m_MoveDir.y -= gravity * Time.deltaTime;

            if(canLook)
            {
              mouseMove.LookRotation(transform, m_Camera.transform);
              AnimControll();
              PlayFootStepAudio();
              controller.Move(m_MoveDir * Time.deltaTime);
            }
        }
        else
        {
            transform.position = Vector3.Lerp(transform.position, currPos, Time.deltaTime * 10f);
            transform.rotation = Quaternion.Lerp(transform.rotation, currRot, Time.deltaTime * 10f);
        }
    }

    void GetInput()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        
        
        m_Input = new Vector2(horizontal, vertical);
        if(m_Input.sqrMagnitude > 1)
            m_Input.Normalize();
        
    }

    void AnimControll()
    {
        anim_Walk = m_Input.magnitude;
        anim.SetFloat("Walk",Mathf.Abs(anim_Walk));
    }

    void PlayFootStepAudio()
    {
        if (!controller.isGrounded || m_Input.magnitude == 0) 
              return;
        
        stepTimer += Time.deltaTime;
        
        if(stepTimer >= 0.5f)
        {
           flip =! flip;
           int stepSound = flip? 0 : 1;
           m_AudioSource.PlayOneShot(m_FootstepSound[stepSound]);
            stepTimer = 0f;
        }
    }

    public bool StopController()
    {
        canLook = false;
        return canLook;
    }
    
    [PunRPC]
    public void DisablePlayer()
    {
        Destroy(gameObject);

        if (!pv.isMine)
        {
            PlayerManager.Instance.OnSpectatedTargetDead();
        }
    }
   
    public void OffCamera()
    {
        if (pv.isMine)
        {
            playerCamera.enabled = false; // 죽은 플레이어 카메라 꺼짐
            flashLight.enabled = false;   // 죽은 플레이어 라이트 꺼짐
        }
    }

    public void Spectate(PhotonPlayerCtrl target)
    {
        if (target == null || !target.gameObject.activeInHierarchy)
        {
            // 로컬 카메라 완전히 끄기 (No Camera Rendering 방지)
            if (pv.isMine && playerCamera != null)
                playerCamera.enabled = false;
        }

        target.playerCamera.enabled = true; // 관전 대상 카메라 켜짐
        target.flashLight.enabled = true;   // 관전 대상 라이트 켜짐

        foreach (var mr in target.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            mr.enabled = false; //로컬이 관전할때 원격 몸이 보이지않도록  
        }
    }


    void OnPhotonInstantiate(PhotonMessageInfo info)
    {
        //info.sender.TagObject = this.GameObject;
        // 네트워크 플레이어 생성시 전달 인자 확인
        object[] data = pv.instantiationData;
    }

    void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        //로컬 플레이어의 위치 정보를 송신
        if (stream.isWriting)
        {
            //박싱
            stream.SendNext(myTr.position);
            stream.SendNext(myTr.rotation);
            stream.SendNext(anim_Walk);
        }
        //원격 플레이어의 위치 정보를 수신
        else
        {
            //언박싱
            currPos = (Vector3)stream.ReceiveNext();
            currRot = (Quaternion)stream.ReceiveNext();
            anim_Walk = (float)stream.ReceiveNext();

            anim.SetFloat("Walk",Mathf.Abs(anim_Walk));
        }

    }
    void RegisterToAllAngels()
    {
        if (m_Camera == null) return;
        var angels = FindObjectsOfType<AngelFSM_NavMesh>();
        foreach (var a in angels)
            a.AddObserver(m_Camera.transform);
    }
}
