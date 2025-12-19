using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("거리")]
    [SerializeField] private float rayDistance = 1.5f;
    [SerializeField] private Camera m_Camera;

    private Ray ray;
    private RaycastHit hitInfo;
    private Iinteractions interaction;
    private Iinteractions lastInteraction;
    private PhotonView pv;

    void Start()
    {
        if (m_Camera == null)
            m_Camera = GetComponentInChildren<Camera>();
        pv = GetComponent<PhotonView>();
    }

    void Update()
    {
        if (!pv.isMine)
            return;

        RaySelected();
    }

    void RaySelected()
    {
        ray = m_Camera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out hitInfo, rayDistance))
        {
            interaction = hitInfo.collider.GetComponent<Iinteractions>();

            if (interaction != null)
            {
                //  Hover 관련 처리 (아이템 등)
                interaction.OnHover();

                //  클릭 상호작용 처리
                if (Input.GetMouseButtonDown(0))
                {
                    PhotonView objPv = hitInfo.collider.GetComponent<PhotonView>();
                    if (objPv != null && hitInfo.collider.TryGetComponent<Door>(out Door door))
                    {
                        // 네트워크로 문 열기/닫기 동기화
                        int dir = GetDirectionToDoor(hitInfo.transform);
                        objPv.RPC("RPC_ToggleDoor", PhotonTargets.All, dir);
                    }
                    else if (objPv != null && hitInfo.collider.TryGetComponent<InteractionItem>(out InteractionItem item))
                    {
                        objPv.RPC("RPC_DeactivateItem", PhotonTargets.All);
                    }
                    else
                    {
                        // 일반 상호작용 (아이템 줍기 등)은 로컬로 실행
                        bool dummy = true;
                        interaction.Interactive(transform, hitInfo.transform, ref dummy);
                    }
                }
            }
        }
        else
        {
            interaction = null;
        }

        // HoverExit 처리
        if (lastInteraction != null && interaction != lastInteraction)
        {
            lastInteraction.OnHoverExit();
        }

        lastInteraction = interaction;
    }

    int GetDirectionToDoor(Transform door)   //이 스크립트(this)는 플레이어의 위치를 판단할 수 있음.
                                             //Door스크립트는 어느쪽 방향으로 회전할 것 인지만 판단.                                       
    {
        Vector3 doorForward = door.forward;
        Vector3 playerToDoor = (door.position - transform.position).normalized;
        float dotProduct = Vector3.Dot(doorForward, playerToDoor);
        return (dotProduct >= 0) ? 1 : -1;
    } 
}