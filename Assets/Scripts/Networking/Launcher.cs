using Photon.Pun;
using UnityEngine;
using Photon.Realtime;
using Photon.Chat;
using UnityEngine.SceneManagement;
using System.Collections;
using ParrelSync;
using System.Collections.Generic;
using System;



public class Launcher : MonoBehaviourPunCallbacks
{
    #region Private Serializable Fields

    /// <summary>
    /// Keep track of the current process. Since connection is asynchronous and is based on several callbacks from Photon,
    /// we need to keep track of this to properly adjust the behavior when we receive call back by Photon.
    /// Typically this is used for the OnConnectedToMaster() callback.
    /// </summary>
    public bool joiningFriend;
    public string leaderUserId = "";
    public List<String> expectedUsers;
    /// <summary>
    /// The maximum number of players per room. When a room is full, it can't be joined by new players, and so new room will be created.
    /// </summary>
    [Tooltip("The maximum number of players per room. When a room is full, it can't be joined by new players, and so new room will be created")]
    [SerializeField]
    private byte maxPlayersPerRoom = 4;

    PlayerInfo playerInfo;

    [SerializeField]
    LobbyManager lobbyManager;

    #endregion

    #region Private Fields

    /// <summary>
    /// This client's version number. Users are separated from each other by gameVersion (which allows you to make breaking changes).
    /// </summary>
    string gameVersion = "1";

    #endregion

    #region MonoBehaviour CallBacks

    /// <summary>
    /// MonoBehaviour method called on GameObject by Unity during early initialization phase.
    /// </summary>
    void Awake()
    {

        playerInfo = GameObject.Find("PlayerInfo").GetComponent<PlayerInfo>();
        // #Critical
        // this makes sure we can use PhotonNetwork.LoadLevel() on the master client and all clients in the same room sync their level automatically
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.NickName = playerInfo.getPlayerName();
    }

    /// <summary>
    /// MonoBehaviour method called on GameObject by Unity during initialization phase.
    /// </summary>
    void Start()
    {
        joiningFriend = false;
        expectedUsers = new List<string>(0);
        leaderUserId = playerInfo.getPlayerName();
        //connect to PhotonChat on launch
        PhotonNetwork.ConnectUsingSettings();
        PhotonNetwork.GameVersion = gameVersion;
    }

    void Update()
    {
        if (joiningFriend)
        {
            PhotonNetwork.JoinRoom(leaderUserId);
        }
    }

    #endregion


    #region Public Methods

    /// <summary>
    /// Start the connection process.
    /// - If already connected, we attempt joining a random room
    /// - if not yet connected, Connect this application instance to Photon Cloud Network
    /// </summary>
    public void Connect()
    {
        // we check if we are connected or not, we join if we are , else we initiate the connection to the server.
        if (PhotonNetwork.IsConnected && expectedUsers.Count == 0)
        {
            // #Critical we need at this point to attempt joining a Random Room. 
            // If it fails, we'll get notified in OnJoinRandomFailed() and we'll create one.
            PhotonNetwork.JoinRandomOrCreateRoom();

        } //if its a full lobby 
        else if(PhotonNetwork.IsConnected && PhotonNetwork.CurrentRoom.PlayerCount == maxPlayersPerRoom) {
            StartCoroutine(waiter(3));
        } else if (PhotonNetwork.IsConnected && PhotonNetwork.CurrentRoom.PlayerCount != maxPlayersPerRoom) {
            PhotonNetwork.CurrentRoom.IsVisible = true;
        }
    }

    public void Disconnect()
    {
        Debug.Log("Called Disconnect(): client left room");
        PhotonNetwork.LeaveRoom();
        lobbyManager.UpdateLobbyInfo(new string[] { playerInfo.getPlayerName(), "", "", "" });
    }

    public void ConnectToRoomByName(string room)
    {
        PhotonNetwork.JoinRoom(room);
    }

    #endregion

    #region MonoBheaviourPunCallbacks Callbacks

    public override void OnConnectedToMaster()
    {
        Debug.Log("OnConnectedToMaster() was called by PUN");
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        Debug.Log("OnJoinRandomFailed() was called by PUN. No random room available, so we create one.\nCalling: PhotonNetwork.CreateRoom");

        // #Critical: we failed to join a random room, maybe none exists or they are all full. No worries, we create a new room.
        if(joiningFriend) {
            PhotonNetwork.JoinRoom(leaderUserId);
        } else {
            PhotonNetwork.CreateRoom(null, new RoomOptions { MaxPlayers = maxPlayersPerRoom });
        }

    }

    public override void OnJoinedRoom()
    {
        if(joiningFriend) {
            joiningFriend = false;
        }
        Debug.Log("OnJoinedRoom() called by PUN. Now this client is in a room.");

        // #Critical: We only load if we are the first player, else we rely on `PhotonNetwork.AutomaticallySyncScene` to sync our instance scene.
        if (PhotonNetwork.CurrentRoom.PlayerCount == 1)
        {
            Debug.Log("Player joined the room");

        }
        else if (PhotonNetwork.CurrentRoom.PlayerCount == maxPlayersPerRoom)
        {
            lobbyManager.OnMatchFound();
        }

        UpdateLobbyInfo(PhotonNetwork.PlayerList);


    }

    public override void OnFriendListUpdate(List<FriendInfo> friendsInfo)
    {
        for (int i = 0; i < friendsInfo.Count; i++)
        {
            FriendInfo friend = friendsInfo[i];
            if (friend.UserId.Equals(leaderUserId))
            {
                ConnectToRoomByName(friend.Room);
            }
        }
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {

        Debug.Log("OnPlayerEnteredRoom() called by PUN. New player joined the lobby");

        if (PhotonNetwork.IsMasterClient && PhotonNetwork.CurrentRoom.PlayerCount == maxPlayersPerRoom && expectedUsers.Count != 3)
        {

            StartCoroutine(waiter(3));

        }
        if (PhotonNetwork.CurrentRoom.PlayerCount == maxPlayersPerRoom && expectedUsers.Count != 3)
        {
            lobbyManager.OnMatchFound();
        }
        UpdateLobbyInfo(PhotonNetwork.PlayerList);


    }

    public override void OnPlayerLeftRoom(Player other)
    {
        Debug.LogFormat("OnPlayerLeftRoom() {0}", other.NickName); // seen when other disconnects
        UpdateLobbyInfo(PhotonNetwork.PlayerList);
    }



    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.LogWarningFormat("Launcher: OnDisconnected() was called by PUN with reason {0}", cause);
    }

    #endregion

    private void UpdateLobbyInfo(Player[] playerlist)
    {
        //update players displayed when they join the room
        string[] nicknames = new string[playerlist.Length];
        for (int i = 0; i < playerlist.Length; i++)
        {
            nicknames[i] = playerlist[i].NickName;
        }
        lobbyManager.UpdateLobbyInfo(nicknames);
    }

    IEnumerator waiter(int num)
    {

        lobbyManager.OnMatchFound();
        yield return new WaitForSeconds(num);
        PhotonNetwork.LoadLevel("ManishMap");
    }

    public void CreatePrivateLobby()
    {
        RoomOptions roomOptions = new RoomOptions();
        roomOptions.IsVisible = false;
        PhotonNetwork.CreateRoom(leaderUserId, roomOptions, null);
    
    }
}

