using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LobbyManager : MonoBehaviour
{
    [SerializeField] GameObject friendInteractionPanel;
    [SerializeField] GameObject bottomSearchBar;
    private bool bottomFunctionIsBlock = false;

    // Start is called before the first frame update
    void Start()
    {
        friendInteractionPanel.SetActive(false);
        bottomSearchBar.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    //Bottom Right buttons
    public void onClickAddFriendSearch()
    {
        bottomFunctionIsBlock = false;
        bottomSearchBar.SetActive(true);
    }

    public void onClickBlockSearch()
    {
        bottomFunctionIsBlock = true;
        bottomSearchBar.SetActive(true);
    }

    public void onClickBottomSearchBarEnter()
    {
        bottomSearchBar.SetActive(false);
        string username = bottomSearchBar.GetComponentInChildren<TMPro.TMP_InputField>().text;
        if (bottomFunctionIsBlock)
        {
            BlockUser(username);
        } else
        {
            AddFriend(username);
        }
    }


    //Backend Functions
    public void BlockUser(string username)
    {
        //Block user by username

        //DEBUG
        print("Blocking User: " + username);
    }

    public void AddFriend(string username)
    {
        //Add friend by username

        //DEBUG
        print("Adding Friend: " + username);
    }
}
