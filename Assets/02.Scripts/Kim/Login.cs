using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

[System.Serializable]
public class LoginResponse
{
    public string token;
    public string status;
}

public class Login
{
    public static string m_userName;
    public static string m_token;
  
    private static IEnumerator PostUserId(string url, System.Action<LoginResponse> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("userId",m_userName);

        using (UnityWebRequest www = UnityWebRequest.Post(url, form))
        {
            yield return www.SendWebRequest();

            string json = www.downloadHandler.text;
            LoginResponse res = JsonUtility.FromJson<LoginResponse>(json);

            if (res.status == "success")
                m_token = res.token;  // 공통 처리

            callback?.Invoke(res);
        }
    }

    public static IEnumerator SendUserId(System.Action<LoginResponse> callback)
    {
        string url = Server_URL.BaseURL + "/controller/login.php";
        yield return PostUserId(url, callback);
    }
    public static IEnumerator CheckUserExist(string userNameInput, System.Action<LoginResponse> callback)
    {
        m_userName = userNameInput;
        string url = Server_URL.BaseURL + "/controller/login_check.php";

        yield return PostUserId(url, callback);
    }
    //서버에 해당하는 데이터가 있는지 확인. 있으면 호출하는함수에서 로직실행.
    //내가 임의로 입력한 "abcd"를 php서버에 전송. "abcd"가 mysql테이블에 존재하는지 확인.
    //있다면 성공반환. 없다면 실패반환.
    
}
