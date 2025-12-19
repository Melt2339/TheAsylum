using UnityEngine;
using ItemOutline;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(PhotonView))]
public class InteractionItem : MonoBehaviour, Iinteractions
{
    private MeshRenderer ren;
    [SerializeField] private SeletedItem seletedItem;
    private PhotonView pv;

    private PhotonView invenPv;
    private Inventory inventory;
    private int tokenCount = 0;
    private SoundManager sMgr;

    void Awake()
    {
        inventory = GameObject.FindGameObjectWithTag("Inventory").GetComponent<Inventory>();
        invenPv = inventory.gameObject.GetComponent<PhotonView>();
        sMgr = GameObject.Find("SoundManager").GetComponent<SoundManager>();
    }
  
    void Start()
    {
        ren = GetComponent<MeshRenderer>();
        if (seletedItem != null)
            seletedItem.Init();
        pv = GetComponent<PhotonView>();
    }

    public void OnHover()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (gameObject.tag == "MainDoor")
            {
                if (inventory.curObj == null)
                {
                    return;
                }
                //inventory.UseItem(inventory.curObj.name);
                invenPv.RPC("UseItem", PhotonTargets.All, inventory.curObj.name);
                // 마스터만 카운트를 증가시키도록 구현
                //if(PhotonNetwork.isMasterClient)
                pv.RPC("TokenCount", PhotonTargets.All);
                if(tokenCount == 10)
                {
                    //PhotonNetwork.LoadLevel("Ending");
                    //SceneManager.LoadScene("Ending");
                    tokenCount = 0;
                    pv.RPC("EndingScene", PhotonTargets.All);
                }
            }
            else
            {
                if(inventory.ItemList.Count >= 10)
                    return;
                //inventory.AddItem(Resources.Load<ItemSO>("Scriptable Objects" + "/Token" + gameObject.name));
                invenPv.RPC("AddItem", PhotonTargets.All, gameObject.name);
                sMgr.PlayEffct(gameObject.transform.position, sMgr.sfxClips[17]);
                gameObject.SetActive(false);
            }         
        }
        if (ren.materials.Length > 1)
            return;
           seletedItem.SeletedOutline(ren);
    }

    public void OnHoverExit()
    {
        if(ren != null)
        seletedItem.NoneSeletedOutline(ren);
    }


    public void Interactive(Transform player, Transform interaction, ref bool stopUpdate)
    {
        if(gameObject.tag == "Hint")
            return;
     
        pv.RPC("RPC_DeactivateItem", PhotonTargets.Others);
    }
    [PunRPC]
    void RPC_DeactivateItem()
    {
        if (gameObject.tag == "MainDoor")
            return;
        if(inventory.ItemList.Count > 10 && gameObject.tag == "Key")
            return;
        if(gameObject.tag == "Hint")
            return;
        gameObject.SetActive(false);
    }

    [PunRPC]
    void EndingScene()
    {
        SceneManager.LoadScene("Ending");
    }

    [PunRPC]
    void TokenCount()
    {
        tokenCount++;
    }
}