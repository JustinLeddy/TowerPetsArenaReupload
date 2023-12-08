using System;
using System.Collections;

using UnityEngine;
using UnityEngine.SceneManagement;

using Photon.Pun;
using Photon.Realtime;
using Photon.Pun.UtilityScripts;
using System.Collections.Generic;
using System.Linq;
using ExitGames.Client.Photon.StructWrapping;
using UnityEditor;
using Unity.Mathematics;
using UnityEngine.Events;
using Unity.VisualScripting;


public class GameManager : MonoBehaviourPunCallbacks
{
    [SerializeField]
    private GameObject bottomBar;

    [SerializeField]
    private GameObject topBar;

    [SerializeField]
    private GameObject leftBar;
    private int[] matchups = new int[4];
    private int[] health = {100,100,0,0};
    [SerializeField] GameObject victory;
    [SerializeField] GameObject defeat;

    void Start() {
        PlayerNumbering.OnPlayerNumberingChanged += OnPlayerNumberingChangedHandler;
        PhotonNetwork.CurrentRoom.IsOpen = false;
        victory.SetActive(false);
        defeat.SetActive(false);
    }

    #region Photon Callbacks

    /// <summary>
    /// Called when the local player left the room. We need to load the launcher scene.
    /// </summary>
    public override void OnLeftRoom()
    {
        SceneManager.LoadScene("LobbyScreen");
    }

    //any behaviour for when an other player leaves the lobby goes here.
    public override void OnPlayerLeftRoom(Player other)
    {
        Debug.LogFormat("OnPlayerLeftRoom() {0}", other.NickName); // seen when other disconnects

        if (PhotonNetwork.IsMasterClient)
        {
            Debug.LogFormat("OnPlayerLeftRoom IsMasterClient {0}", PhotonNetwork.IsMasterClient); // called before OnPlayerLeftRoom
        }
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        //right here we assign everything we need to
        PhotonNetwork.LocalPlayer.GetPlayerNumber();

    }

    private void OnPlayerNumberingChangedHandler()
    {
        Debug.Log("OnPlayerNumberChanged() called: Initialized Matchups");
        this.setMatchups();
    }

    #endregion

    #region Public Methods

    //Any behaviour for when the player leaves the room goes here.
    public void LeaveRoom()
    {
        PhotonNetwork.LeaveRoom();
    }

    //Returns a list of object type PhotonNetwork.Player
    // see https://doc-api.photonengine.com/en/pun/current/class_photon_1_1_realtime_1_1_player.html
    public List<Player> getAllPlayers()
    {
        List<Player> players = new List<Player>();
        Dictionary<int, Player> playerDict = PhotonNetwork.CurrentRoom.Players;

        foreach (KeyValuePair<int, Player> player in playerDict)
        {
            players.Add(player.Value);
        }

        return players;
    }

    public bool isMyClient()
    {
        return PhotonNetwork.LocalPlayer.IsLocal;
    }

    public bool clientIsMaster()
    {
        return PhotonNetwork.LocalPlayer.IsMasterClient;
    }

    #endregion

    public void setMatchups()
    {
        try
        {
            this.matchups[0] = 1;
        }
        catch (Exception e)
        {
            matchups = new int[4];
        }
        //for now lets just hard lock it for testing
        this.matchups[0] = 1;
        this.matchups[1] = 0;
        this.matchups[2] = 3;
        this.matchups[3] = 2;

        //TODO: more complex matchup system here \/\/\/\/\/

    }

    public int getMatchup(int playerNum)
    {
        return matchups[playerNum];
    }

    public int getHealth(int playerNum) {
        if(playerNum == -1) {
            return 0;
        } else {
            return health[playerNum];
        }
    }
    #region RPCs

    [PunRPC]
    public void updateHealth(int playerNum, int new_health){
        Debug.LogFormat("Updating player number {0} to health {1}", playerNum,new_health);
        //update background value
        health[playerNum] = new_health;

        //grab nicknames
        Player[] playerlist = PhotonNetwork.PlayerList;
        string[] nicknames = new string[4];
        for(int i = 0; i < 4; i++) {
            if(i >= playerlist.Length) {
                nicknames[i] = "Bro" + i;
            } else {
                nicknames[i] = playerlist[i].NickName;
            }

        }

        //update UI values
        leftBar.GetComponent<LeftPanel>().UpdateLeftBar(nicknames,health,100);

        //update health bar local
        if(playerNum == PhotonNetwork.LocalPlayer.GetPlayerNumber() && playerNum != -1) {
            bottomBar.GetComponent<BottomBar>().updatePlayerHealth(new_health);    
        }

        //print health values
        Debug.LogFormat("Player Healths: {0}, {1}, {2}, {3}", health[0], health[1], health[2], health[3]);

        if(health[PhotonNetwork.LocalPlayer.GetPlayerNumber()] <= 0) {
            Debug.Log("You've been defeated");
            defeat.SetActive(true);
            //play defeat
            defeat.GetComponent<AudioSource>().Play();
            StartCoroutine(EndProtocol());
        } else {
            //check if everyone else is dead
            int deadCount = 0;
            for(int i = 0; i < 4; i++) {
                if(i != PhotonNetwork.LocalPlayer.GetPlayerNumber() && health[i] <= 0) {
                    deadCount++;
                }
            }
            if(deadCount == 3) {
                Debug.Log("You've won!");
                
                victory.SetActive(true);
                //play victory
                victory.GetComponent<AudioSource>().Play();
                StartCoroutine(EndProtocol());
            }
        }
    }

    IEnumerator EndProtocol()
    {
        yield return new WaitForSeconds(8);
        PhotonNetwork.LeaveRoom();
        PhotonNetwork.LoadLevel("ManishMap");
    }

    #endregion

}
