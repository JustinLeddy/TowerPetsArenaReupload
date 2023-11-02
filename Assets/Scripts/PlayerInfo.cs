using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class PlayerInfo : MonoBehaviour
{
    public static String username;
    public static String[] friends;

    // Start is called before the first frame update
    void Start()
    {
       DontDestroyOnLoad(gameObject);
       friends = new string[0];
    }

    public void UpdatePlayerName(String newUsername) {
        username = newUsername;
    }
    public String getPlayerName() {
        return username;
    }

    public String[] getFriendList() {
        return friends;
    }

    public void setFriendList(String[] newFriends) {
        friends = newFriends;
    }


}
