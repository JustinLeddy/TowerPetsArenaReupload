using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Pun.UtilityScripts;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BattleHandler : MonoBehaviourPun
{
    [SerializeField] private GameObject phaseText;
    bool battling = false;
    float lastPlaced;
    [SerializeField] public PlayerVariables playerVariables;
    [SerializeField] public GameObject cowTroop;
    [SerializeField] public GameObject pigTroop;
    [SerializeField] public GameObject elephantTroop;
    [SerializeField] public GameObject PIBTroop;
    [SerializeField] public GameObject PorcupineTroop;
    [SerializeField] public GameObject OtterTroop;
    [SerializeField] public GameObject ArmadilloTroop;
    [SerializeField] public GameObject SheepTroop;

    [SerializeField] private GameManager gameManager;
    private ArrayList remainingArmy;
    private int pathNum = -1;
    private bool pathSet;

    private bool updatedHealth = false;

    private Dictionary<string, GameObject> troopTypes;
    // Start is called before the first frame update
    void Start()
    {
        troopTypes = new Dictionary<string, GameObject> { { "Cow", cowTroop }, { "Pig", pigTroop }, { "PigInBlanket", PIBTroop }, { "Elephant", elephantTroop }, { "Otter", OtterTroop }, { "Armadillo", ArmadilloTroop }, { "Porcupine", PorcupineTroop }, { "Sheep", SheepTroop } };
        pathSet = false;
    }

    // Update is called once per frame
    void Update()
    {
        //set pathNum if its not been set yet
        
        lastPlaced += Time.deltaTime;
        if (phaseText.GetComponent<TextMeshProUGUI>().text.Equals("Battle"))
        {
            if(!pathSet) {
                updatedHealth = false;
                gameManager.setMatchups();
                pathNum = gameManager.getMatchup(PhotonNetwork.LocalPlayer.GetPlayerNumber());
                Debug.LogFormat("Set pathNum to {0} for player number {1}",pathNum, PhotonNetwork.LocalPlayer.GetPlayerNumber());
                pathSet = true;
            }
            
            battling = true;
            if (remainingArmy.Count > 0 && lastPlaced > 1)
            {
                lastPlaced = 0;
                object[] array = remainingArmy.ToArray();
                GameObject g = (GameObject)array[0];
                //Debug.Log(g.gameObject.name);
                GameObject toMake;
                troopTypes.TryGetValue(g.gameObject.name, out toMake);
                
                Debug.Log("Instantiating troop " + toMake.name.Substring(0,toMake.name.Length-1) + pathNum);
                
                //Instantiate(toMake);
                PhotonNetwork.Instantiate(toMake.name.Substring(0,toMake.name.Length-1) + pathNum, new Vector3(0,0,0), Quaternion.AngleAxis(0,new Vector3(0,0,0)),0);
                //set path to local player's matchup

                remainingArmy.RemoveAt(0);
                playerVariables.playerArmy.RemoveAt(0);
                Destroy(g);
            }

        }
        else if(phaseText.GetComponent<TextMeshProUGUI>().text.Equals("Building")) {
            battling = false;
            pathSet = false;
            remainingArmy = (ArrayList)playerVariables.playerArmy.Clone();
            
            if(PhotonNetwork.LocalPlayer.GetPlayerNumber() != -1 && !updatedHealth) {
                updatedHealth = true;
                gameManager.photonView.RPC("updateHealth", RpcTarget.All,PhotonNetwork.LocalPlayer.GetPlayerNumber(), playerVariables.health);
            }
        }
        else
        {
            updatedHealth = false;
            battling = false;
            pathSet = false;
            remainingArmy = (ArrayList)playerVariables.playerArmy.Clone();
        }
    }

    //helper methods
    void scheduleRoundRobin() {
        //get all living players

        //assign them a number from 0-3 that is not their own number

        //alert the player to update their army's pathing value.

    }

}
