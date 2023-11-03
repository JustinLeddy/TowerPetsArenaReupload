using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using Photon.Realtime;

public class GamestateInitializer : MonoBehaviour
{
 
    //client makse their player variable
    public void initiateMe() {
        GameObject player = PhotonNetwork.Instantiate("PlayerVariables", new Vector3(0,0,0), Quaternion.identity, 0);
        player.GetComponent<PlayerVariables>().assignPlayerName(PhotonNetwork.NickName);
    }
}
