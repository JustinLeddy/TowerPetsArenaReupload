using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoldenTower : MonoBehaviour, IEffectTrigger
{

    PlayerVariables player; 
    [SerializeField] int resource_gain = 80;

    //call at correct phase transition - Store all GoldenTowers a player owns to do this
    public void effect(){
         //ToDo: add resource
         player.AddResources(resource_gain);
    }

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectsWithTag("Player")[0].GetComponent<PlayerVariables>();
        player.Add_Resource_Tower(this);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
