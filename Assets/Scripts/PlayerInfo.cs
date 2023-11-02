using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class PlayerInfo : MonoBehaviour
{
    public static String username;
    public static String[] friends;
    public static String[] blocked;

    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }

    public void UpdatePlayerName(String newUsername)
    {
        username = newUsername;
    }
    public String getPlayerName()
    {
        return username;
    }

    public String[] getFriendList()
    {
        return friends;
    }
    public String[] getBlockedList()
    {
        return blocked;
    }
    public void setFriendList(string[] list)
    {
        friends = list;
    }
    public void setBlockedList(string[] list)
    {
        blocked = list;
    }

}
