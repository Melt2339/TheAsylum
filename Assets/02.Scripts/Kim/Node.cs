using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static System.Enum;

public enum ColorsType
{
    Red,
    Yellow,
    Green,
    Blue,
    Cyan,
    Gray,
    Magenta,
    White,
    Black
}

public class Node : MonoBehaviour, Iinteractions
{
    private int m_row = 0;
    private int m_col = 0;

    //private Node m_parent;

    private Renderer m_Ren;
    private ColorsType colors;
    public List<Color> colorsList = new List<Color>();
    public bool IsQuizNode {get; set;} = false;
    public int Row { get { return m_row; } }
    public int Col { get { return m_col; } }
    public Vector3 Pos { get { return transform.position; } set { transform.position = value; } }
    public Renderer MeshRen { get { return m_Ren; } set { m_Ren = value; } }
   
    //public void Reset()
    //{
    //    m_parent = null;
    //}

    //public void SetParent(Node parent)
    //{
    //    m_parent = parent;
    //}

    public void SetNode(int row, int col) //9번 호출
    {
        m_row = row;
        m_col = col;
    }

    public void SetColor(ColorsType colorType)
    {
        if (m_Ren == null)
            m_Ren = GetComponent<Renderer>();

        Color color = Color.red;

        switch(colorType)
        {
            case ColorsType.Red:
                color = Color.red;
                break;
            case ColorsType.Yellow:
                color = Color.yellow;
                break;
            case ColorsType.Green:
                color = Color.green;
                break;
            case ColorsType.Blue:
                color = Color.blue;
                break;
            case ColorsType.Cyan:
                color = Color.cyan;
                break;
            case ColorsType.Gray:
                color = Color.gray;
                break;
            case ColorsType.Magenta:
                color = Color.magenta;
                break;
            case ColorsType.White:
                color = Color.white;
                break;
            case ColorsType.Black:
                color = Color.black;
                break;
        }

        colors = colorType;
        
        m_Ren.material = new Material(m_Ren.sharedMaterial); //프리팹 Node 메테리얼을 가져와야하기에 참조메테리얼(sharedMaterial) 
        m_Ren.material.color = color;
    }

    public void Interactive(Transform player, Transform interaction, ref bool stopUpdate)
    {
    }

    public void OnHover()
    {
        if(IsQuizNode) return;
        if (Input.GetMouseButtonDown(0))
        {
            if(PhotonNetwork.isMasterClient && PhotonNetwork.playerList.Length >=2)
            {
               ColorNodeManager.Instance.CheckClicked(m_Ren.material.color);
            }
            if(ColorNodeManager.Instance.IsSingleMode)
            {
                preColorNodeManager.Instance.CheckClicked(m_Ren.material.color);
            }
        }   
    }
    public void OnHoverExit()
    {
    }
}
