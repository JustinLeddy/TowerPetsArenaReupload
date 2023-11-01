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
    [SerializeField] TextMeshProUGUI loginErrorText;
    [SerializeField] TextMeshProUGUI signUpErrorText;
    
    [SerializeField] PlayerInfo playerInfo;

    databaseFunctions db;
    
    void Start(){
        db = GameObject.Find("databaseFunctions").GetComponent<databaseFunctions>();
        loginErrorText.gameObject.SetActive(false);
        signUpErrorText.gameObject.SetActive(false);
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
        bool error = false;
        if (error)
        {
            string errorText = "Error";
            loginErrorText.SetText(errorText);
            loginErrorText.gameObject.SetActive(true);
        }
        else
        {
            loginErrorText.gameObject.SetActive(false);
            db.getUser(usernameField.text);
            playerInfo.UpdatePlayerName(usernameField.text);
            SceneManager.LoadScene("LobbyScreen");
        }
    }

    public void OnClickSignUp()
    {
        //TODO: verify if username is unique
        bool error = true;
        if (error)
        {
            string errorText = "Error";
            signUpErrorText.SetText(errorText);
            signUpErrorText.gameObject.SetActive(true);
        }
        else
        {
            signUpErrorText.gameObject.SetActive(false);
            db.createUser(usernameField.text, passwordField.text);

            OnClickAlreadyHaveAccount();
        }
    }
    
}
