using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class ProfilePage : MonoBehaviour
{

    [SerializeField]
    private PlayerVariables pv;

    [SerializeField] TMP_Text Username; //.text = pv.getUsername();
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

    }

    public void wantChange()
    {
        SceneManager.LoadSceneAsync(2);

    }

    public void wantFriends()
    {
        SceneManager.LoadSceneAsync(4);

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
        //db.deleteAccount(Username.text)
        SceneManager.LoadSceneAsync(1);
    }


}