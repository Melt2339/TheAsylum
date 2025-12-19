using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static System.Enum;

public class ColorNode : MonoBehaviour
{
    [HideInInspector] public Node[,] m_nodeArr;
    [HideInInspector] public Node m_node; 
    [HideInInspector] public Node m_nodes; 
    [HideInInspector] public int m_nodeCount = 3;
    [HideInInspector] public Node m_nodePrefab;
    [HideInInspector] public Transform m_root;
    private int m_nodeOne = 1;
    public Color saveColor;
    private ColorsType lastQuizColor;
    private float agnmentAngle = 90f;
    private static readonly System.Random r = new System.Random();

    void Awake()
    {
        m_root = transform.Find("Board");
        m_nodePrefab = Resources.Load<Node>("Node");
    }

    
    public void CreateNode(int nodeCount)
    {
        m_nodeArr = new Node[nodeCount, nodeCount];
        int count = 0;
        NodeLocation();
        List<ColorsType> uniqueColors = GetUniqueColors(nodeCount * nodeCount);
        
        for (int row = 0; row < nodeCount; ++row)
        {
            for(int col = 0; col< nodeCount; ++col)
            {
                m_nodes = Instantiate(m_nodePrefab, Vector3.zero,m_nodePrefab.transform.rotation, m_root);
                m_nodes.name = "Node :" + count++;
                m_nodeArr[row, col] = m_nodes;
                m_nodes.SetNode(row, col);
                m_nodes.transform.localPosition = new Vector3(col * 3, -row * 3, 0);
                m_nodes.SetColor(uniqueColors[row * nodeCount + col]);
            }
        }
    }
    
    void NodeLocation()
    {
        m_nodePrefab.transform.rotation = Quaternion.Euler(0f, 0f, agnmentAngle);
        m_root.rotation = Quaternion.Euler(0f, agnmentAngle, 0f);
    }

    public void CreateOneNode(int nodeOne)
    {
         List<ColorsType> uniqueColors = GetUniqueColors(nodeOne);

        NodeLocation();
        m_node = Instantiate(m_nodePrefab, Vector3.zero,m_nodePrefab.transform.rotation , m_root);
        m_node.transform.localPosition = new Vector3(3,-3,0);
        m_node.name = "Quiz_Node";
        m_node.SetColor(uniqueColors[r.Next(uniqueColors.Count)]);
        m_node.IsQuizNode = true;
    }

    private List<ColorsType> GetUniqueColors(int neededCount)
    {
        List<ColorsType> colors = new List<ColorsType>((ColorsType[])GetValues(typeof(ColorsType)));

        for(int i = colors.Count -1; i > 0; i--) 
        {
            int j = r.Next(i + 1); 
            ColorsType temp = colors[i]; 
            colors[i] = colors[j];
            colors[j] = temp;
        }

        if(neededCount > colors.Count)
            neededCount = colors.Count;

        return colors.GetRange(0, neededCount);
    }


    public Node FindNode(bool active) 
    {
        if(m_node == null) 
            CreateOneNode(m_nodeOne);
        Node quiz_node = m_node;
         
        if (active)
        {
            
            List<ColorsType> colors = new List<ColorsType>((ColorsType[])GetValues(typeof(ColorsType)));
            ColorsType newColor;

            do
            {
                newColor = colors[r.Next(colors.Count)];
            } while (newColor == lastQuizColor && colors.Count > 1);

            quiz_node.SetColor(newColor);
            lastQuizColor = newColor;
        }
        else
        {
            saveColor = quiz_node.MeshRen.material.color;
        }

        quiz_node.gameObject.SetActive(active);
        return quiz_node;
    }

   public void FindNodes(bool active)
   {
       if (m_nodeArr == null)
           CreateNode(m_nodeCount);

        if (active)
        {
            List<ColorsType> uniqueColors = GetUniqueColors(m_nodeCount * m_nodeCount);
            int index = 0;

            for (int row = 0; row < m_nodeCount; row++)
            {
                for (int col = 0; col < m_nodeCount; col++)
                {
                    if (m_nodeArr[row, col] != null)
                    {
                        m_nodeArr[row, col].SetColor(uniqueColors[index++]); 
                        m_nodeArr[row, col].gameObject.SetActive(true);
                    }
                }
            }
        }
        else
        {
            for (int row = 0; row < m_nodeCount; row++)
            {
                for (int col = 0; col < m_nodeCount; col++)
                {
                    if (m_nodeArr[row, col] != null)
                        m_nodeArr[row, col].gameObject.SetActive(false);
                }
            }
        }
   }
}
