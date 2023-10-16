using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SupportTower : MonoBehaviour, IUpgradable
{

    private int level = 1;
    private List<ISupportable> support_list = new List<ISupportable>();
    [SerializeField] float range = 3.0f;

    private void Start() {
        SetRange(range);
    }

    private void OnTriggerEnter(Collider other) {
        if(other.CompareTag("Tower")) {
            print("TowerFound");
            try {
                ISupportable tower = other.gameObject.GetComponent<ISupportable>();
                print(tower);
                tower.ReceiveSupport(level);
                support_list.Add(tower);
            } catch {
                print("missing support");
            }
        }
    }

    private void OnTriggerExit(Collider other) {
        if(other.CompareTag("Tower")) {
            ISupportable tower = other.gameObject.GetComponent<ISupportable>();
            tower.LoseSupport();
            support_list.Remove(tower);
        }
    }

       //update collider radius
public void SetRange(float new_range) {
    CapsuleCollider capsule = GetComponent<CapsuleCollider>();
    capsule.radius = new_range;
    range = new_range;
}

    public void RemoveSupport() {
        foreach (ISupportable tower in support_list) {
            tower.LoseSupport();
            support_list.Remove(tower);
        }
    }
/**
    private void OnDestroy() {
        foreach (ISupportable tower in support_list) {
            tower.LoseSupport();
            support_list.Remove(tower);
        }
    }
*/
 //fields for Upgrades
    [SerializeField] int cost = 100;
    [SerializeField] float increase_effect_factor = .8f;
    [SerializeField] float increase_range_factor = .5f;

    public int powerUpgradeLevel = 0;
    public int effectUpgradeLevel = 0;
    public int rangeUpgradeLevel = 0;
 
    public int Upgrade1(int upgrade_val) {
        int upCost = 0;
        if (powerUpgradeLevel < 5)
        {
            powerUpgradeLevel++;
            level++; //could be used 
            upCost = rangeUpgradeLevel * 50;
            cost += upCost;

        }
        return upCost;
    }
    public string Upgrade1Type() {
        return "Support power level (no purpose yet)";
    }
    public int NextUpgrade1Cost(){
        return (powerUpgradeLevel+1)*50;
    }
    public int Upgrade1Level() {
        return powerUpgradeLevel;
    }

        //default cooldown - Effect slowness increase
    public int Upgrade2(double upgrade_val){
       return 0;
    }
    public string Upgrade2Type(){
        return "";
    }
    public int NextUpgrade2Cost(){
        return -1;
    }
    public int Upgrade2Level() {
        return -1;    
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

}
