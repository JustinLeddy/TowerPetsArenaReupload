using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon.StructWrapping;


public class GamestateOperations
{

    //GameManager manage;

    private static PhotonView playerLocal = GetLocalPlayerVar().GetComponent<PhotonView>();
    //PhotonView player2;

    public static GameObject GetLocalPlayerVar() {
        GameObject[] playervars = GameObject.FindGameObjectsWithTag("Player");
        foreach(GameObject player in playervars) {
            PhotonView playerNetworkObject = player.GetComponent<PhotonView>();
            if (playerNetworkObject.IsMine){
                return player;
            }
        }
        return null;
    }

    //sends a list of my towers w/ contents to opponent via server
    public static void UpdateMyTowers(ArrayList towers) {
        playerLocal.RPC("SetTowers", RpcTarget.AllViaServer, towers);
    }

    //sends troops to opponent via server
    public static void SendTroops(ArrayList troops) {
        playerLocal.RPC("SetArmy", RpcTarget.AllViaServer, troops);
    }
}