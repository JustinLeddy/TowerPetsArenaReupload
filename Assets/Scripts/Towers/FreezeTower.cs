using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//script associated with a tower to track and choose a single target to attack
public class FreezeTower : MonoBehaviour, IUpgradable, IPossessed
{

    private PlayerVariables owner;

    [SerializeField] float slow_factor = 0.7f;
    [SerializeField] float range = 4.0f;

    [SerializeField] int cost = 100;
    [SerializeField] float increase_effect_factor = .8f;
    [SerializeField] float increase_range_factor = .5f;

    public int damageUpgradeLevel = 0;
    public int effectUpgradeLevel = 0;
    public int rangeUpgradeLevel = 0;
 
public int Upgrade1(int upgrade_val) {
    return 0;
}
public string Upgrade1Type() {
    return "";
}
public int NextUpgrade1Cost(){
    return -1;
}
public int Upgrade1Level() {
    return -1;
}

    //default cooldown - Effect slowness increase
public int Upgrade2(double upgrade_val){
       int upCost = 0;
        if (effectUpgradeLevel < 5)
        {
            effectUpgradeLevel++;
            slow_factor -= (slow_factor * increase_effect_factor * effectUpgradeLevel);
            upCost += effectUpgradeLevel * 50;
            cost += upCost;
        }
        return upCost;
}
public string Upgrade2Type(){
    return "effect increase";
}
public int NextUpgrade2Cost(){
    return (effectUpgradeLevel+1) * 50;
}
public int Upgrade2Level() {
    return effectUpgradeLevel;    
}



    //default range
public int Upgrade3(float upgrade_val) {
        int upCost = 0;
        if (rangeUpgradeLevel < 5)
        {
            rangeUpgradeLevel++;
            range += range * increase_range_factor * rangeUpgradeLevel;
            SetRange(range); //apply range to collider
            upCost = rangeUpgradeLevel * 50;
            cost += upCost;

        }
        return upCost;
}
public string Upgrade3Type(){
    return "range increase";
}

public int NextUpgrade3Cost(){
    return (rangeUpgradeLevel+1) * 50;
}
public int Upgrade3Level() {
    return rangeUpgradeLevel;
}

public int getSellValue() {
    return cost;
}

    //update collider radius
public void SetRange(float new_range) {
    CapsuleCollider capsule = GetComponent<CapsuleCollider>();
    capsule.radius = new_range;
    range = new_range;
}

//Targeting feature        
    private List<Troop> target_list; 
    private double delay_value;
    
    private void Start() {
        SetOwner(GamestateOperations.GetLocalPlayerVar().GetComponent<PlayerVariables>());
        target_list = new List<Troop>();

    }

    //Shoot
    private void Update() {
        /**delay_value += Time.deltaTime; //increase time since attack
        if(delay_value > attack_delay) {
            Troop target = GetTarget();
            SetTarget(GetTarget());
            target_list.remove(target);
            delay_value = 0; //reset delay value
        }*/
    }

    //Add Troops as targets - first entered is default target
    private void OnTriggerEnter(Collider other) {
        if(other.gameObject.CompareTag("Troop")) {
            print("Enter troop - Take speed");
            Troop attacking = other.gameObject.GetComponent<Troop>();
            if(attacking != null && attacking.playerVariables == owner) {
                try {
                    //target_list.Add(other.gameObject.GetComponent<Troop>().GetTroop());      // highest prio =  first enetered 
                    Troop troop = other.gameObject.GetComponent<Troop>().GetTroop();
                    if (!troop.isSlowed()) {
                        troop.InflictSlow(slow_factor);
                    }
                } catch {
                    print("Troop tag - missing Troop class (shouldn't happen)");
                }
            } 
        }
    }

    //Remove Troops as Targets
    private void OnTriggerExit(Collider other) {
        if(other.gameObject.CompareTag("Troop")) {
            //target_list.Remove(other.gameObject.GetComponent<Troop>().GetTroop()); //remove the exiting Troop from being targeted        
            Troop troop = other.gameObject.GetComponent<Troop>().GetTroop();
            if (troop.isSlowed()) {
                print("Give back speed");
                troop.ReturnSpeed();
            }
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
        /**if (troop != null) {

            //Do not slow slowed troops
            if(target.isSlowed()) {
                target_list.remove(target);
                return;
            }

            print("Slowness?: ");
            print(troop.InflictSlow());
        }*/
    }

    public void SetOwner(PlayerVariables player) {
        owner = player;
    }


}
