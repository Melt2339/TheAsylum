using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class LobbyManager : MonoBehaviour
{
    [SerializeField] private GameObject textCommand;
    [SerializeField] private GameObject mainLobby;
    [SerializeField] private GameObject userInputField;
    [SerializeField] private GameObject roomLobby;
    [SerializeField] private GameObject joinMembership;
    [SerializeField] private InputField registerInputField; // 회원가입용
    [SerializeField] private InputField loginInputField;    // 로그인용
    [SerializeField] private GameObject registerText;
    [SerializeField] private GameObject registerCommand;
    [SerializeField] private GameObject languagePanel;
    [HideInInspector] public string loginName;
    [SerializeField] private InputField nameField;
    public void UserInputField()
    {
        mainLobby.SetActive(false);
        userInputField.SetActive(true);
        languagePanel.SetActive(false);
    }

    public void BackPreLobby() //로비 화면으로 돌아가기
    {
        userInputField.SetActive(false);
        mainLobby.SetActive(true);
        loginInputField.text = null;
        textCommand.SetActive(false);
    }

    public void BackPreUserInputField() //이전유저입력 창으로 돌아가기
    {
        joinMembership.SetActive(false);
        userInputField.SetActive(true);

        registerText.SetActive(false);
        registerCommand.SetActive(false);
        loginInputField.text = null;
        registerInputField.text = null;
    }


    public void NextRoomLobby() //방목록 로비로 들어가기
    {
        //데이터베이스 로직
        //string inputName = loginInputField.text.Trim();
        //Login.m_userName = inputName;
        //StartCoroutine(Login.CheckUserExist(inputName, OnLoginResponse));

        if(nameField.text.Trim() == "")
            return;
        else
        {
            loginName = nameField.text;
            userInputField.SetActive(false);
            roomLobby.SetActive(true);
        }
    }

    public void OnLoginResponse(LoginResponse response)
    {
        if (response.status == "success")
        {
            loginName = Login.m_userName;
            userInputField.SetActive(false);
            roomLobby.SetActive(true);
            return;
        }
        else
        {
            Debug.Log("존재하지 않는 유저입니다.");
            textCommand.SetActive(true);
            return;
        }
    }

    public void EnterRegistration() //회원가입창 들어가기
    {
        userInputField.SetActive(false);
        joinMembership.SetActive(true);

        textCommand.SetActive(false);
    }

    //public void SaveUserName() //유저 이름 저장(회원 가입)
    //{
    //    string name = registerInputField.text.Trim();
    //    if (name.Length >= 3f)
    //    {
    //        Login.m_userName = name;
    //        StartCoroutine(Login.SendUserId(RegisterAndGetToken));
    //    }
    //    else
    //    {
    //        registerText.SetActive(false);
    //        registerCommand.SetActive(true);
    //    }
    //}
   
    public void RegisterAndGetToken(LoginResponse response)
    {
       if (response.status == "success")
       {
           registerText.SetActive(true);
           registerCommand.SetActive(false);
           Debug.Log("회원가입 완료! 저장된 토큰: " + Login.m_token);
       }
       else if (response.status == "exist")
       {
           registerText.SetActive(false);
           registerCommand.SetActive(true);
           Debug.Log("이미 존재하는 유저입니다.");
       }
       else
       {
           registerText.SetActive(false);
           registerCommand.SetActive(true);
           Debug.Log("회원가입 실패");
       }
    }

    public void LanguageActiveT() => languagePanel.SetActive(true);
    public void LanguageActiveF() => languagePanel.SetActive(false);
    
    public void QuitGame()
    {
       #if UNITY_EDITOR
            EditorApplication.isPlaying = false; 
       #else
           Application.Quit(); 
       #endif
    }
}
