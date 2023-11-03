using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamestateOperations
{




    //sends a list of my towers w/ contents to opponent via server
    UpdateMyTowers(ArrayList towers) {
        PhotonView.RPC("SetTowers", MasterClient, towers);
        PhotonView.RPC("RelayToOpponent", MasterClient, 'o');
    }

    //sends troops to opponent via server
    SendTroops(ArrayList troops) {
        PhotonView.RPC("SetArmy", MasterClient, troops);
        PhotonView.RPC("RelayToOpponent", MasterClient, 'r');
    }

    //Relays messages to opponent if master client
    RelayToOpponent(char signal) {
            // Tower to opponent
        if (signal == 'o') {

        
        }

        if (signal == 'r') {

        
        }

    }

}
