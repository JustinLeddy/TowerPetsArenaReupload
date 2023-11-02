using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using UnityEngine.Networking;

public class ProfilePage : MonoBehaviour
{

    [SerializeField]
    private PlayerVariables pv;

    private PlayerInfo playerInfo;

    [SerializeField] TMP_Text Username;
    [SerializeField]
    private GameObject UserProfile;
    [SerializeField]
    private GameObject ChangePassword;

    [SerializeField]
    private GameObject DeleteAccount;

    public string newPass;

    public string reNewPass;



    private databaseFunctions db;

    public void Start()
    {
        playerInfo = GameObject.Find("PlayerInfo").GetComponent<PlayerInfo>();
        Username.text = playerInfo.getPlayerName();


    }

    public void wantChange()
    {
        SceneManager.LoadSceneAsync(2);

    }

    public void wantFriends()
    {
        SceneManager.LoadSceneAsync(5);

    }

    public void wantDelete()
    {
        SceneManager.LoadSceneAsync(3);

    }

    public void closeChange()
    {
        SceneManager.LoadSceneAsync("UserProfile");

    }

    public void submitNewPassword()
    {
        if (String.Equals(newPass, reNewPass))
        {
            db.changePassword(Username.text, newPass);
            SceneManager.LoadSceneAsync("UserProfile");

        }
        else
        {
            print("Passwords do not match");
        }

    }

    public void setNew(string s)
    {
        newPass = s;
    }

    public void setReNew(string s)
    {
        reNewPass = s;
    }


    public void closeAccountDelete()
    {
        SceneManager.LoadSceneAsync("UserProfile");

    }

    public void deleteAccount()
    {
        StartCoroutine(db.deleteUser(Username.text, (UnityWebRequest req) =>
        {
            if (req.isNetworkError || req.isHttpError)
            {
                Debug.Log($"{req.error}: {req.downloadHandler.text}");
            }
            else
            {
                Debug.Log("Account deleted");
                SceneManager.LoadSceneAsync(5);
            }
        }));

    }


}