using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System;


[Serializable] //유니티가 해당클래스 혹은 구조체를 읽고 저장할 수 있도록
               //직렬화(데이터를 저장 혹은 전송할 수 있는 형태로 바꾸는 것)
               //가능하게만드는 기능
public struct LocalizationData
{
    public string PlayButton;
    public string LanguageButton;
    public string ExitButton;

    public string BackButton;
    public string InputButton;
    public string SignupButton;
    public string CommandText;

    public string SbackButton;
    public string SaveButton;
    public string SuccessText;
    public string WarningText;

    public string RoomText;
    public string RoomTextEnter;
    public string RoomTextCreate;
}


[Serializable]
public class LocalizationRoot  //확장성, 안정성,유지보수를 위해 클래스를 만듦.
{                             
    public LocalizationData Localization; //JSON 키 이름과 필드 이름이 일치해야 함
}



public class LanguageManager : MonoBehaviour //static은 직렬화불가 (인스펙터에 안보임)
{
    public static LanguageManager Instance;   

    public static Dictionary<string, string> Data = new Dictionary<string, string>();
    public static event Action OnLanguageChanged;
    public static LocalizationData CurrentData;

    void Awake()
    {
        Instance = this;
    }

    IEnumerator Start()
    {
        string savedLang = PlayerPrefs.GetString("Language", "korean"); //저장된 string형 데이터 로드
        yield return LoadLanguage(savedLang); 
    }

    public void ChangeLanguage(string lang) //LanguageButton스크립트의 string language가 korean혹은 english = lang
    {
        StartCoroutine(LoadLanguage(lang)); //ex: lang = english

        PlayerPrefs.SetString("Language", lang); //언어저장
        PlayerPrefs.Save();  //언어저장
    }

    public IEnumerator LoadLanguage(string lang)
    {
        UnityWebRequest www = UnityWebRequest.Get(Server_URL.BaseURL + "/controller/getLocalization.php?lang=" + lang); //lang: korean or english
        yield return www.SendWebRequest();

        LocalizationRoot root = JsonUtility.FromJson<LocalizationRoot>(www.downloadHandler.text);
        CurrentData = root.Localization;

        Data = ToDictionary(CurrentData);

        OnLanguageChanged?.Invoke(); // 이 줄에 쓴 이유. 언어 파일이 로딩된상태임  OnLanguageChanged 에 구독한 함수들 호출.
    }

    public Dictionary<string, string> ToDictionary(LocalizationData data)
    {
        Dictionary<string, string> dict = new Dictionary<string, string>();
        System.Reflection.FieldInfo[] fields = typeof(LocalizationData).GetFields();

        foreach (var field in fields)
        {
            dict.Add(field.Name, (string)field.GetValue(data));
        }
        return dict;
    }
}