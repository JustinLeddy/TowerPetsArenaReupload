using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting.FullSerializer;
using UnityEngine.Networking;

public class LoginInputManager : MonoBehaviour
{
    [SerializeField] GameObject loginUI;
    [SerializeField] GameObject signUpUI;
    [SerializeField] TMP_InputField usernameField;
    [SerializeField] TMP_InputField passwordField;
    [SerializeField] TextMeshProUGUI loginErrorText;
    [SerializeField] TextMeshProUGUI signUpErrorText;

    [SerializeField] PlayerInfo playerInfo;
    [SerializeField] TMP_InputField usernameSignUpField;
    [SerializeField] TMP_InputField passwordSignUpField;
    databaseFunctions db;

    void Start()
    {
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
        string response = "";
        byte[] data = System.Text.Encoding.ASCII.GetBytes(passwordField.text);
        string hash = new System.Security.Cryptography.SHA256Managed().ComputeHash(data).ToHexString();
        StartCoroutine(db.getUser(usernameField.text, (UnityWebRequest req) =>
    {
        if (req.isNetworkError || req.isHttpError)
        {
            Debug.Log($"{req.error}: {req.downloadHandler.text}");
        }
        else
        {
            response = req.downloadHandler.text;
            if (response.Equals("{\"document\":null}"))
            {
                Debug.Log("User does not exist");
                loginErrorText.gameObject.SetActive(true);
            }
            else
            {
                string password = response.Substring(response.IndexOf("Password\":\"") + 11, response.IndexOf("\",\"Friends\":") - response.IndexOf("Password\":\"") - 11);
                if (password.Equals(hash))
                {
                    playerInfo.UpdatePlayerName(usernameField.text);
                    SceneManager.LoadScene("LobbyScreen");
                }
                else
                {
                    Debug.Log("Wrong username or password");
                    loginErrorText.gameObject.SetActive(true);
                }
            }

        }
    }));

        //
    }

    public void OnClickSignUp()
    {
        //TODO: verify if username is unique
        string response;
        StartCoroutine(db.getUser(usernameSignUpField.text, (UnityWebRequest req) =>
    {
        if (req.isNetworkError || req.isHttpError)
        {
            Debug.Log($"{req.error}: {req.downloadHandler.text}");
        }
        else
        {
            response = req.downloadHandler.text;
            if (response.Equals("{\"document\":null}"))
            {
                Debug.Log("Creating new User");
                StartCoroutine(db.createUser(usernameSignUpField.text, passwordSignUpField.text, (UnityWebRequest req) =>
                {
                    if (req.isNetworkError || req.isHttpError)
                    {
                        Debug.Log($"{req.error}: {req.downloadHandler.text}");
                    }
                    else
                    {
                        playerInfo.UpdatePlayerName(usernameSignUpField.text);
                        //TODO: take user back to login instead of lobby scene
                        SceneManager.LoadScene("LobbyScreen");
                    }
                }));
            }
            else
            {
                Debug.Log("User Exists");
                signUpErrorText.gameObject.SetActive(true);
            }
        }

    }));

    }
}
