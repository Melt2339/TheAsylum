using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Respawn : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
              if (PlayerManager.Instance.IsSpectatorEnding)
              {
                    SceneManager.LoadScene("Title");
                    Cursor.lockState = CursorLockMode.None;
              }
              else
              {
                   PlayerManager.Instance.EnterSpectatorMode();
              }
        }
    }
    
          
        
}
