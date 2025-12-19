using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ItemOutline
{
    [Serializable]
    public class SeletedItem
    {
        public Material outline;
        public Material saveOutline;
        MeshRenderer ren;
        public List<Material> materialList = new List<Material>();
        public void Init()
        {
            // outline = new Material(Shader.Find("Draw/OutlineShader"));
            Shader shader = Resources.Load<Shader>("ItemOutlineShader");
            if (shader != null)
                outline = new Material(shader);
            else
                Debug.Log("1234");
        }
      
        public void SeletedOutline(MeshRenderer render)
        {
            materialList.Clear();
            materialList.AddRange(render.sharedMaterials);
            materialList.Add(outline);

            render.materials = materialList.ToArray();
        }

        public void NoneSeletedOutline(MeshRenderer render)
        {
            materialList.Clear();
            materialList.AddRange(render.sharedMaterials);
            materialList.RemoveAll(Material => Material.shader.name == ("Draw/OutlineShader"));
           
            render.materials = materialList.ToArray();
        }
    }
}