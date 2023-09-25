using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//script associated with a tower to track and choose a single target to attack
public class TowerTargeting : MonoBehaviour
{

    //private DataStructure TargetList (Heap, Linked list, Tree?) 

    private List<Troop> target_list; 
    //[SerializeField] private double attack_delay = 5.00;
    int attack_delay = 1;
    private double delay_value;


    private void Start() {
        target_list = new List<Troop>(0);

    }

    private void Update() {
        delay_value += Time.deltaTime; //increase time since attack
        if(delay_value > attack_delay) {
            SetTarget(GetTarget());
            delay_value = 0; //reset delay value
        }
    }

    //track troop as target (when target zone entered)
    private void OnTriggerEnter(Collider other) {
        if(other.gameObject.CompareTag("Troop")) {
            target_list.Add(other.gameObject.GetComponent<Troop>());      // highest prio =  first enetered 
        }
    }

    //remove troop as target (when target zone left behind)
    private void OnTriggerExit(Collider other) {
        if(other.gameObject.CompareTag("Troop")) {
            target_list.Remove(other.gameObject.GetComponent<Troop>()); //remove the exiting Troop from being targeted        
        }
    }

    public Troop GetTarget() {
        Troop target;
        //first element put in list retrieval
        try {
            target = target_list[0]; //Could not find documentation of accessing element by
        } catch  {
            target = null;
        }
        return target;
    }

    public void SetTarget(Troop troop) {
        print("Hit! - \n"); //test print
    }

}
