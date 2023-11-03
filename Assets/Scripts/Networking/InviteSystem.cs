using UnityEngine;
using Photon.Chat;
using Photon.Pun;
using UnityEngine.UI;
using ExitGames.Client.Photon;
using ParrelSync;
using System.Resources;
using System;
using Unity.VisualScripting.Dependencies.Sqlite;
using System.Collections.Generic;

public class InviteSystem : MonoBehaviour, IChatClientListener
{
    PlayerInfo playerInfo;

    [SerializeField]
    LobbyManager lobbyManager;
    ChatClient chatClient;

    [SerializeField]
    Launcher launcher;

    String username;
    bool isConnected;


    #region General
    void Start()
    {
        playerInfo = GameObject.Find("PlayerInfo").GetComponent<PlayerInfo>();
        username = playerInfo.getPlayerName();
        isConnected = true;
        chatClient = new ChatClient(this);
        chatClient.ChatRegion = "US";
        chatClient.Connect(PhotonNetwork.PhotonServerSettings.AppSettings.AppIdChat, PhotonNetwork.AppVersion, new AuthenticationValues(username));
        Debug.Log("Connected to chat client");
    }

    void Update()
    {
        chatClient.Service();
    }

    #endregion

    #region PrivateChat
    public void SendInvite(string destinationUser)
    {
        if (destinationUser != "")
        {
            bool send = chatClient.SendPrivateMessage(destinationUser, "invite");
            if (send)
            {
                Debug.Log("Sent invite to " + destinationUser);
            }
        }
    }

    public void SendDenyInvite(string destinationUser)
    {
        if (destinationUser != "")
        {
            chatClient.SendPrivateMessage(destinationUser, "deny");
            
            Debug.Log("Sent denial to " + destinationUser);
        }
    }

    public void SendFriendReq(string destinationUser)
    {
        if (destinationUser != "")
        {
            chatClient.SendPrivateMessage(destinationUser, "friend");
            Debug.Log("Sent friend request to " + destinationUser);
        }
    }
    public void SendFriendReqApproval(string destinationUser)
    {
        if (destinationUser != "")
        {
            chatClient.SendPrivateMessage(destinationUser, "addFriend");
            Debug.Log("Sent friend req approval to " + destinationUser);
        }
    }

    public void SendAcceptInvite(string destinationUser)
    {
        if (destinationUser != "")
        {
            chatClient.SendPrivateMessage(destinationUser, "acceptInvite");
            Debug.Log("Sent accept invite to " + destinationUser);
        }
    }

    public void SendRemoveFriend(string destinationUser)
    {
        if (destinationUser != "")
        {
            chatClient.SendPrivateMessage(destinationUser, "removeFriend");
            Debug.Log("Sent remove friend to " + destinationUser);
        }
    }
    public void SendRemoveFriendConfirm(string destinationUser)
    {
        if (destinationUser != "")
        {
            chatClient.SendPrivateMessage(destinationUser, "removeFriendConfirm");
            Debug.Log("Sent remove friend to " + destinationUser);
        }
    }

    #endregion

    #region Callbacks

    public void OnPrivateMessage(string sender, object message, string channelName)
    {

        //block all messages from blocked users, this prevents invites and friend requests
        List<string> blocked = new List<string>(playerInfo.getBlockedList());
        if(blocked.Contains(sender)) {
            return;
        }


        Debug.Log(string.Format("(Received) {0}: {1}", sender, message));
        if (!sender.Equals(username))
        {
            if (message.Equals("invite"))
            {
                //display invite received from "sender"
                lobbyManager.ReceiveLobbyInv(sender);
            }
            else if (message.Equals("friend"))
            {
                //display friend request from "sender"
                lobbyManager.ReceiveFriendReq(sender);
                
            }
            else if (message.Equals("addFriend"))
            {
                //add sender to friends list
                lobbyManager.AddFriend(sender);
                lobbyManager.UpdateUIFriendsSlots();

            } else if(message.Equals("acceptInvite"))
            {
                
                Debug.Log("Creating a private lobby because invite was accepted.");
                //create a room and make it invisible.
                launcher.leaderUserId = username;
                launcher.expectedUsers.Add(sender);
                launcher.CreatePrivateLobby();

            } else if(message.Equals("removeFriend"))
            {
                //check if 
                lobbyManager.RemoveFriend(sender);
            } 
            else if(message.Equals("removeFriendConfirm"))
            {
                //check if 
                lobbyManager.FriendRemoved(sender);
            }
        }
    }

    public void OnGetMessages(string channelName, string[] senders, object[] messages)
    {
        throw new System.NotImplementedException();
    }
    public void DebugReturn(DebugLevel debugLevel, string message)
    {
        print(message);
    }

    public void OnChatStateChange(ChatState state)
    {
        if (state == ChatState.Uninitialized)
        {
            isConnected = false;
        }
    }

    public void OnStatusUpdate(string user, int status, bool gotMessage, object message)
    {
        throw new System.NotImplementedException();
    }

    public void OnDisconnected()
    {
        //throw new System.NotImplementedException();
    }

    public void OnConnected()
    {
        Debug.Log("Connected to Photon Chat");
        //throw new System.NotImplementedException();
    }

    public void OnSubscribed(string[] channels, bool[] results)
    {
        throw new System.NotImplementedException();
    }

    public void OnUnsubscribed(string[] channels)
    {
        throw new System.NotImplementedException();
    }

    public void OnUserSubscribed(string channel, string user)
    {
        throw new System.NotImplementedException();
    }
    public void OnUserUnsubscribed(string channel, string user)
    {
        throw new System.NotImplementedException();
    }
    #endregion

}