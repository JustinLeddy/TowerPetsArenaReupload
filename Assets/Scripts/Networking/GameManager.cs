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


public class GameManager : MonoBehaviourPunCallbacks
{
    void Start()
    {
        PhotonNetwork.CurrentRoom.IsOpen = false;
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


    #region Private Methods

    void LoadArena()
    {
        if (!PhotonNetwork.IsMasterClient)
        {
            Debug.LogError("PhotonNetwork : Trying to Load a level but we are not the master Client");
            return;
        }
        Debug.LogFormat("PhotonNetwork : Loading arena : {0}", PhotonNetwork.CurrentRoom.PlayerCount);
        PhotonNetwork.LoadLevel("ManishMap");
    }

    #endregion
}
