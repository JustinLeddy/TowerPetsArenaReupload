using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
public class LoginInputManager : MonoBehaviour
{
    [SerializeField] GameObject loginUI;
    [SerializeField] GameObject signUpUI;
    [SerializeField] TMP_InputField usernameField;
    [SerializeField] TMP_InputField passwordField;
    
    [SerializeField] PlayerInfo playerInfo;

    databaseFunctions db;
    
    void Start(){
        db = GameObject.Find("databaseFunctions").GetComponent<databaseFunctions>();
    }

    public void OnClickCreateAccount()
    {
        loginUI.SetActive(false);
        signUpUI.SetActive(true);
    }

    public void OnClickAlreadyHaveAccount()
    {
        loginUI.SetActive(true);
        signUpUI.SetActive(false);
    }

    public void OnClickLogin() 
    {
        //TODO: verify username exists, then verify password
        db.getUser(usernameField.text);
        playerInfo.UpdatePlayerName(usernameField.text);
        SceneManager.LoadScene("LobbyScreen");
    }

    public void OnClickSignUp()
    {
        //TODO: verify if username is unique
        db.createUser(usernameField.text,passwordField.text);
        playerInfo.UpdatePlayerName(usernameField.text);
        SceneManager.LoadScene("LobbyScreen");
    }
    
}
