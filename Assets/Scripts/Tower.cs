using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//script associated with a tower to track and choose a single target to attack
public class Tower : MonoBehaviour, IUpgradable
{

    //upgrade support
        //basic variables - different towers may have different values due to serializefield
    [SerializeField] double attack_delay = 1.0f;
    [SerializeField] int damage_value = 50;
    [SerializeField] float range = 4.0f;

        //default damage
public void Upgrade1(int upgrade_val){
    damage_value = upgrade_val;
}
public string Upgrade1Type(){
    return "damage increase";   
}

    //default cooldown
public void Upgrade2(double upgrade_val){
    attack_delay = upgrade_val;
}
public string Upgrade2Type(){
    return "speed increase";
}

    //default range
public void Upgrade3(float upgrade_val) {
    range = upgrade_val;
    SetRange(upgrade_val);
}
public string Upgrade3Type(){
    return "range increase";
}



    //update collider radius
public void SetRange(float range) {
    CapsuleCollider capsule = GetComponent<CapsuleCollider>();
    capsule.radius = range;
}

//Targeting feature        
    private List<Troop> target_list; 
    private double delay_value;
    
    private void Start() {
        target_list = new List<Troop>();

    }

    //Shoot
    private void Update() {
        delay_value += Time.deltaTime; //increase time since attack
        if(delay_value > attack_delay) {
            SetTarget(GetTarget());
            delay_value = 0; //reset delay value
        }
    }

    //Add Troops as targets - first entered is default target
    private void OnTriggerEnter(Collider other) {
        if(other.gameObject.CompareTag("Troop")) {
            print("Enter troop - ");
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

    //targe as first in list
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
        if (troop != null) {
            print("Killed?: ");
            print(troop.DamageTroop(damage_value));
        }
    }




}
