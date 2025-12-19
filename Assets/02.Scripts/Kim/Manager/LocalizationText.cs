using UnityEngine;
using UnityEngine.UI;

public class LocalizationText : MonoBehaviour
{
    public string key;
    private Text text;

    void Awake()
    {
        text = GetComponent<Text>();
    }

    void OnEnable() //활성화될때 호출
    {
        LanguageManager.OnLanguageChanged += UpdateText; //구독
        UpdateText();
    }

    void OnDisable() //비활성화될때 호출
    {
        LanguageManager.OnLanguageChanged -= UpdateText;
    }

    public void UpdateText() //언어변경될때마다 호출
    {
        if (LanguageManager.Data.ContainsKey(key)) //만약 인스펙터에 설정한 키 이름과
        {                                          //딕셔너리에 저장된 키 이름과 일치한다면..
            text.text = LanguageManager.Data[key]; //딕셔너리의 키가 아닌 값으로..
        }
    }
}
