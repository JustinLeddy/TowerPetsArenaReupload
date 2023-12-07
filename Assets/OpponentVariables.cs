using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class OpponentVariables : MonoBehaviourPun
{
    

    // Start is called before the first frame update
    void Start()
    {
        //initialize all the opponent variable data
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Accessor to update other players' data
    [PunRPC]
    void updateHealth(int playerNum, int health) {
        
    }   
}
