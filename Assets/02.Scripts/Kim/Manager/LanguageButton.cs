
using UnityEngine;

public class LanguageButton : MonoBehaviour
{
     public string language; //한국어 버튼, 영어 버튼에 각각 인스펙터에 korean, english 
     public void OnClickLanguage()
     {
         LanguageManager.Instance.ChangeLanguage(language);
     }
}
