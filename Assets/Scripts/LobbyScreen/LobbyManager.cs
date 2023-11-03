using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Linq;
using Photon.Pun;

public class LobbyManager : MonoBehaviour
{
    [SerializeField] GameObject profilePanel;
    [SerializeField] GameObject playerSlots;
    [SerializeField] GameObject friendSlots;
    public bool online = false;
    private float queueTimer = 0;

    [SerializeField] GameObject friendInteractionPanel;
    public string currSelectedFriend = "";
    [SerializeField] GameObject bottomSearchBar;
    private bool bottomFunctionIsBlock = false;
    [SerializeField] GameObject friendRequestPanel;
    private string currFRUsername = "";
    [SerializeField] GameObject lobbyInvitePanel;
    private string currLobbyInviteUsername = "";
    [SerializeField] GameObject invitePanel;
    [SerializeField] Launcher launcher;
    [SerializeField] GameObject findMatchButton;
    [SerializeField] GameObject cancelQueueButton;
    [SerializeField] GameObject matchFoundPanel;

    //Prefabs
    [SerializeField] GameObject friendPrefab;

    [SerializeField] InviteSystem inviteSystem;

    [SerializeField] databaseFunctions db;

    private PlayerInfo playerInfo;
    //Player Information
    public string playerUsername = "Username";
    public List<string> friends = new List<string>(new string[] { "" });
    public List<string> blocked = new List<string>(new string[] { "" });
    //Lobby Information
    public string[] players;

    // Start is called before the first frame update
    void Start()
    {
        playerInfo = GameObject.Find("PlayerInfo").GetComponent<PlayerInfo>();
        friendInteractionPanel.SetActive(false);
        bottomSearchBar.SetActive(false);
        friendRequestPanel.SetActive(false);
        lobbyInvitePanel.SetActive(false);
        invitePanel.SetActive(false);

        UpdatePlayerInfo();
        UpdateLobbyInfo(new string[] { playerUsername, "", "", "" });
        CheckForFriendReq();
        CheckForLobbyInvite();
    }

    // Update is called once per frame
    void Update()
    {
        if (cancelQueueButton.activeSelf)
        {
            queueTimer += Time.deltaTime;
            // Calculate minutes and seconds
            int minutes = Mathf.FloorToInt(queueTimer / 60f);
            int seconds = Mathf.FloorToInt(queueTimer % 60f);

            // Update the UI text to display the timer
            cancelQueueButton.GetComponentInChildren<TMPro.TextMeshProUGUI>().SetText(string.Format("{0:00}:{1:00}", minutes, seconds));
        }
    }

    //Profile Button
    public void onClickProfileButton()
    {
        SceneManager.LoadScene("UserProfile");
    }

    //Find Match Button
    public void onClickFindMatch()
    {
        queueTimer = 0;
        findMatchButton.SetActive(false);
        cancelQueueButton.SetActive(true);

        if (online)
        {
            EnterQueue();
        }
    }

    public void onClickCancelQueue()
    {
        queueTimer = 0;
        findMatchButton.SetActive(true);
        cancelQueueButton.SetActive(false);

        if (online)
        {
            LeaveQueue();
            launcher.Disconnect();
        }
    }

    //Player Slots
    public void UpdateUIPlayerSlots()
    {
        //Show Players in lobby
        for (int i = 0; i < 4; i++)
        {
            string username = "";
            if (i < players.Length)
            {
                username = players[i];
            }
            if (username == "")
            {
                playerSlots.transform.GetChild(i).GetChild(0).gameObject.SetActive(false);
                playerSlots.transform.GetChild(i).GetChild(2).gameObject.SetActive(false);
                playerSlots.transform.GetChild(i).GetChild(3).gameObject.SetActive(true);
            }
            else
            {
                playerSlots.transform.GetChild(i).GetChild(2).GetChild(1).GetComponent<TMPro.TextMeshProUGUI>().SetText(username);

                playerSlots.transform.GetChild(i).GetChild(0).gameObject.SetActive(true);
                playerSlots.transform.GetChild(i).GetChild(2).gameObject.SetActive(true);
                playerSlots.transform.GetChild(i).GetChild(3).gameObject.SetActive(false);
            }
        }
    }

    public void onClickPlayerSlot()
    {
        invitePanel.SetActive(true);
    }

    public void onClickInviteFriendEnter()
    {
        string username = invitePanel.transform.GetChild(0).GetChild(2).GetChild(0).GetComponent<TMPro.TMP_InputField>().text;
        InviteFriendToLobby(username);
    }

    public void onClickExitInvitePanel()
    {
        invitePanel.SetActive(false);
    }

    //Lobby Invite
    public void ShowLobbyInvite(string username)
    {
        currLobbyInviteUsername = username;
        lobbyInvitePanel.transform.GetChild(0).gameObject.GetComponent<TMPro.TextMeshProUGUI>().SetText(username);

        lobbyInvitePanel.SetActive(true);
    }
    public void onClickAcceptLobbyInv()
    {
        AcceptLobbyInv(currLobbyInviteUsername);
        lobbyInvitePanel.SetActive(false);
    }

    public void onClickDenyLobbyInv()
    {
        RemoveLobbyInv(currLobbyInviteUsername);
        lobbyInvitePanel.SetActive(false);
    }


    //Friends Slots
    public void UpdateUIFriendsSlots()
    {
        //Destroy current friends
        int numFriends = friendSlots.transform.childCount;
        for (int i = 1; i < numFriends; i++)
        {
            Destroy(friendSlots.transform.GetChild(i).gameObject);
        }

        //Show new friends
        for (int i = 0; i < friends.Count; i++)
        {
            string username = friends[i];
            GameObject newFriend = Instantiate(friendPrefab);
            newFriend.transform.GetChild(0).GetComponent<TMPro.TextMeshProUGUI>().SetText(username);
            newFriend.GetComponent<FriendButton>().interactionPanel = friendInteractionPanel;
            newFriend.GetComponent<FriendButton>().lobbyManager = this;
            newFriend.transform.SetParent(friendSlots.transform);
        }
    }

    public void RemoveFriendSlot(string username)
    {
        int numFriends = friendSlots.transform.childCount;
        for (int i = 1; i < numFriends; i++)
        {
            if (friendSlots.transform.GetChild(i).GetChild(0).gameObject.GetComponent<TMPro.TextMeshProUGUI>().text == username)
                Destroy(friendSlots.transform.GetChild(i).gameObject);
        }
    }

    //Friend Request Panel
    public void ShowFriendReq(string username)
    {
        currFRUsername = username;
        friendRequestPanel.transform.GetChild(0).gameObject.GetComponent<TMPro.TextMeshProUGUI>().SetText(username);

        friendRequestPanel.SetActive(true);
    }

    public void onClickAcceptFR()
    {
        inviteSystem.SendFriendReqApproval(currFRUsername);
        AddFriend(currFRUsername);
        friendRequestPanel.SetActive(false);
    }

    public void onClickDenyFR()
    {
        RemoveFriendReq(currFRUsername);
        friendRequestPanel.SetActive(false);
    }

    //Friend Interaction Panel
    public void onClickInviteFriend()
    {
        
        friendInteractionPanel.SetActive(false);
        InviteFriendToLobby(currSelectedFriend);
    }

    public void onClickRemoveFriend()
    {
        friendInteractionPanel.SetActive(false);
        RemoveFriend(currSelectedFriend);
    }

    public void onClickBlockFriend()
    {
        friendInteractionPanel.SetActive(false);
        BlockFriend(currSelectedFriend);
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
        }
        else
        {
            SendFriendReq(username);
        }
    }


    //Backend Functions
    public void UpdatePlayerInfo()
    {
        //Update player variables
        playerUsername = playerInfo.getPlayerName();
        friends = new List<String>(playerInfo.getFriendList());
        blocked = new List<String>(playerInfo.getBlockedList());
        //UI updates
        profilePanel.transform.GetChild(1).gameObject.GetComponent<TMPro.TextMeshProUGUI>().SetText(playerUsername);
        UpdateUIFriendsSlots();
    }

    public void UpdateLobbyInfo(string[] newPlayers)
    {
        //Update lobby information variable

        players = newPlayers;

        UpdateUIPlayerSlots();
    }

    public void BlockUser(string username)
    {
        //Block user by username
        List<string> blocked = new List<string>(playerInfo.getBlockedList());
        blocked.Add(username);
        playerInfo.setBlockedList(blocked.ToArray());
        StartCoroutine(db.addBlockedUser(playerUsername, username));
        //DEBUG
        print("Blocking User: " + username);
        
    }

    public void SendFriendReq(string username)
    {
        //Send friend request by username
        inviteSystem.SendFriendReq(username);

        //DEBUG
        print("Sending Friend Request to: " + username);
    }

    public void InviteFriendToLobby(string username)
    {
        //Invite friend to lobby by username
        inviteSystem.SendInvite(username);
        //DEBUG
        print("Inviting Friend to Lobby: " + username);
    }

    public void RemoveFriend(string username)
    {
        //Remove friend by username
        inviteSystem.SendRemoveFriendConfirm(username);      
        List<string> friends = new List<string>(playerInfo.getFriendList());
        friends.Remove(username);
        playerInfo.setFriendList(friends.ToArray());
        RemoveFriendSlot(username);
        StartCoroutine(db.removeFriend(playerUsername, username));

        //DEBUG
        print("Removing Friend: " + username);
    }

    public void FriendRemoved(string username) { 

        //doesnt send confirm
        List<string> friends = new List<string>(playerInfo.getFriendList());
        friends.Remove(username);
        playerInfo.setFriendList(friends.ToArray());
        RemoveFriendSlot(username);
        StartCoroutine(db.removeFriend(playerUsername, username));

        //DEBUG
        print("Removing Friend: " + username);

    }

    public void BlockFriend(string username)
    {

        //Block friend by username
        RemoveFriend(username);
        BlockUser(username);

        //DEBUG
        print("Blocking Friend: " + username);
    }

    public void CheckForFriendReq()
    {
        //Check if a friend request was received

        bool receivedFR = false; //Change as needed

        if (receivedFR)
        {
            string username = "User";

            //DEBUG
            print("Received Friend Request From: " + username);

            ShowFriendReq(username);
        }
    }

    public void ReceiveFriendReq(string username)
    {
        //Call upon receiving a friend request

        //DEBUG
        print("Received Friend Request From: " + username);

        ShowFriendReq(username);
    }

    public void CheckForLobbyInvite()
    {
        //Check if a lobby invite was received

        bool receivedLobbyInv = false; //Change as needed

        if (receivedLobbyInv)
        {
            string username = "User";

            //DEBUG
            print("Received Lobby Invite From: " + username);

            ShowLobbyInvite(username);
        }
    }

    public void ReceiveLobbyInv(string username)
    {
        //Call upon receiving a lobby invite

        //DEBUG
        print("Received Lobby Invite From: " + username);

        ShowLobbyInvite(username);
    }

    public void AddFriend(string username)
    {
        //Accept a friend request and add a friend
        if(playerInfo.getFriendList().Length == 0) {
            playerInfo.setFriendList(new string[1]{username});
            UpdatePlayerInfo();
            print("Accepted Friend Request From: " + username);
            StartCoroutine(db.addFriend(playerUsername,username));
            return;
        }
        List<String> friendTemp = new List<string>(playerInfo.getFriendList());
        if(!friendTemp.Contains(username)) { 
            friendTemp.Add(username);
            playerInfo.setFriendList(friendTemp.ToArray());
            StartCoroutine(db.addFriend(playerUsername,username));
            UpdatePlayerInfo();
        }
        //DEBUG
        print("Accepted Friend Request From: " + username);
    }

    public void RemoveFriendReq(string username)
    {
        //Deny friend request and remove it 

        //DEBUG
        print("Denied Friend Request From: " + username);
    }

    public void AcceptLobbyInv(string username)
    {

        //Accept a lobby invite, start looking for the room my friend is in
        launcher.leaderUserId = username;
        launcher.joiningFriend = true;

        inviteSystem.SendAcceptInvite(username);

        UpdateUIPlayerSlots();
        //DEBUG
        print("Accepted Lobby Invite From: " + username);
    }

    public void RemoveLobbyInv(string username)
    {
        //Deny a lobby invite and remove it

        //DEBUG
        print("Denied Lobby Invite From: " + username);
    }

    public void EnterQueue()
    {
        //Code to enter queue for a match
        launcher.Connect();

        //DEBUG
        print("Entering Queue");
    }

    public void LeaveQueue()
    {
        //Code to leave queue for match

        //DEBUG
        print("Leaving Queue");
    }

    public void OnMatchFound()
    {
        matchFoundPanel.SetActive(true);
    }
}
