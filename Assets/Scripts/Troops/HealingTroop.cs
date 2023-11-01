using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//applied to AOE object like support tower/freeze tower/ tower...
public class HealingTroop : MonoBehaviour
{

        //basic variables - different towers may have different values due to serializefield
    [SerializeField] double heal_delay = 1.0f;
    [SerializeField] int heal_value = 50;
    [SerializeField] float range = 3.0f;

    //support tower fields
        //values chosen for clarity, not game 
    //    bool support = false;
    //[SerializeField] int damage_support_buff = 250;
    //[SerializeField] double cooldown_support_reduction_factor = .5f;
    //[SerializeField] float range_support_multiplier = 1;

//Targeting feature        
    private List<Troop> target_list; 
    private double delay_value;
    
    private void Start() {
        target_list = new List<Troop>();
        SetRange(range);
    }

    //Shoot
    private void Update() {
        delay_value += Time.deltaTime; //increase time since attack
        //cooldown passed, or reduced cooldown passed
        if(delay_value > heal_delay) {
            //SetTarget(GetTarget());
            foreach(Troop ally in target_list) {
                if(ally != this.gameObject) {
                    ally.HealTroop(heal_value); //(testing)
                }
            }
            delay_value = 0; //reset delay value
        }
    }

    //Add Troops as targets - first entered is default target
    private void OnTriggerEnter(Collider other) {
        if(other.gameObject.CompareTag("Troop")) {
            print("Enter troop - Healing");
            try {
                target_list.Add(other.gameObject.GetComponent<Troop>().GetTroop());      // highest prio =  first enetered 
            } catch {
                print("Troop tag - missing Troop class");
            }
        } 
    }

    //Remove Troops as Targets
    private void OnTriggerExit(Collider other) {
        if(other.gameObject.CompareTag("Troop")) {
            target_list.Remove(other.gameObject.GetComponent<Troop>().GetTroop()); //remove the exiting Troop from being targeted        
        }
    }

    public void SetRange(float range) {
        CapsuleCollider capsule = GetComponent<CapsuleCollider>();
        capsule.radius = range;
    }

}
