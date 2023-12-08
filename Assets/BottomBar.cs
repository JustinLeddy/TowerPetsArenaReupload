using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using Photon.Pun.UtilityScripts;

public class BottomBar : MonoBehaviour
{
    [SerializeField]
    private TMPro.TextMeshProUGUI username;

    [SerializeField]
    private TMPro.TextMeshProUGUI opponent;

    [SerializeField]
    private GameManager gameManager;

    [SerializeField]
    
    // Start is called before the first frame update
    void Start()
    {
        //set username
        username.SetText(PhotonNetwork.LocalPlayer.NickName);

    }

    void Update() {


    }

    public void updateOpponentByPlayerNum(int playerNum) {

        int opponentNum = gameManager.getMatchup(playerNum);
        Player[] players = PhotonNetwork.PlayerListOthers;
        foreach(Player player in players) {
            if(player.GetPlayerNumber() == opponentNum) {
                opponent.SetText(player.NickName);
                break;
            }
        }

        //update health bar

    }
}
