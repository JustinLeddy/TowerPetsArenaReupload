using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    
    [SerializeField] public PlayerVariables playerVariables;
    [SerializeField] public timer timer;
    [SerializeField] private GameObject fastTroopPrefab;
    [SerializeField] private GameObject tankTroopPrefab;
    [SerializeField] private GameObject goldCounter;
    private bool spawnedWave = false;
    // Start is called before the first frame update
    void Start()
    {
        //go through 
    }

    // Update is called once per frame
    void Update()
    {
        if(timer.GetPhase() == 2) {
            if(!spawnedWave) {
                //TODO: spawn in troops from playerVariables
                playerVariables.SubtractResources(100);

                spawnedWave = true;
            }
            print("We are in battle");
        }
        else {
            spawnedWave = false;
        }
    }
}
