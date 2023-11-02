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

    private PlayerInfo playerInfo;

    [SerializeField] TMP_Text Username;

    [SerializeField]
     TMP_InputField newPass;

    [SerializeField]
    TMP_InputField reNewPass;



    [SerializeField] private databaseFunctions db;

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
        SceneManager.LoadSceneAsync(0);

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
        if (String.Equals(newPass.text, reNewPass.text))
        {
            StartCoroutine(db.changePassword(playerInfo.getPlayerName(), newPass.text));
            SceneManager.LoadSceneAsync("UserProfile");

        }
        else
        {
            //Do you not want to have a ui popup here?
            print("Passwords do not match");
        }

    }


    public void closeAccountDelete()
    {
        SceneManager.LoadSceneAsync("UserProfile");

    }

    public void deleteAccount()
    {
        StartCoroutine(db.deleteUser(playerInfo.getPlayerName(), (UnityWebRequest req) =>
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