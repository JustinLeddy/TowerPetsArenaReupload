using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//script associated with a tower to track and choose a single target to attack
public class Tower : MonoBehaviour, IUpgradable, ISupportable, IPossessed
{

    [SerializeField] PlayerVariables towerOwner;
    //basic variables - different towers may have different values due to serializefield
    [SerializeField] double attack_delay = 1.0f;
    [SerializeField] int damage_value = 50;
    [SerializeField] float range = 4.0f;
    [SerializeField] bool detectsStealthy = false;
    //support tower fields
    //values chosen for clarity, not game 
    bool support = false;
    [SerializeField] int damage_support_buff = 250;
    [SerializeField] double cooldown_support_reduction_factor = .5f;
    [SerializeField] float range_support_multiplier = 1;

    //Targeting feature        
    private List<Troop> target_list;
    private double delay_value;

    private void Start()
    {
        SetOwner(GamestateOperations.GetLocalPlayerVar().GetComponent<PlayerVariables>());
        target_list = new List<Troop>();
        SetRange(range);
    }

    //Shoot
    private void Update()
    {
        delay_value += Time.deltaTime; //increase time since attack
        //cooldown passed, or reduced cooldown passed
        if (delay_value > attack_delay || (delay_value > attack_delay * cooldown_support_reduction_factor && support))
        {
            SetTarget(GetTarget());
            delay_value = 0; //reset delay value
        }
    }

    //Add Troops as targets - first entered is default target
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Troop"))
        {
            Troop attacker = other.gameObject.GetComponent<Troop>();
            //filters to troops attacking Tower owner 
            if ( attacker != null && attacker.playerVariables == towerOwner) {
                print("Enter troop - ");
                try
                {
                    if (detectsStealthy)
                    {
                        target_list.Add(other.gameObject.GetComponent<Troop>().GetTroop());
                    }
                    else if (other.gameObject.GetComponent<Troop>().GetTroop().isStealthy == false){
                        target_list.Add(other.gameObject.GetComponent<Troop>().GetTroop());
                    }
                    // highest prio =  first enetered 
                }
                catch
                {
                    print("Troop tag - missing Troop class(Shouldn't happen ever anymore)");
                }
            }
        }
    }

    //Remove Troops as Targets
    private void OnTriggerExit(Collider other)
    {
        print("Exit Trigger");
        if (other.gameObject.CompareTag("Troop"))
        {
            print("Removing troop");
            target_list.Remove(other.gameObject.GetComponent<Troop>()); //remove the exiting Troop from being targeted        
        }
    }

    //targe as first in list
    public Troop GetTarget()
    {
        Troop target;
        //first element put in list retrieval
        try
        {
            target = target_list[0]; //Could not find documentation of accessing element by
        }
        catch
        {
            target = null;
        }
        return target;
    }

    public void SetTarget(Troop troop)
    {
        if (troop != null)
        {
            if (support)
            {
                print("supported");
                print(troop.DamageTroop(damage_value + damage_support_buff));
                return;
            }
            print("Killed?: ");
            print(troop.DamageTroop(damage_value));
        }
    }

    public void SetOwner(PlayerVariables player) {
        towerOwner = player;
    }

    public void ReceiveSupport(int level)
    {
        support = true;
    }

    public void LoseSupport()
    {
        support = false;
    }

    //Upgrades - Some code from Greg + cost

    //fields for Upgrades
    [SerializeField] int cost = 100;
    [SerializeField] float increase_damage_factor = .5f;
    [SerializeField] float increase_speed_factor = .8f;
    [SerializeField] float increase_range_factor = .5f;

    public int damageUpgradeLevel = 0;
    public int speedUpgradeLevel = 0;
    public int rangeUpgradeLevel = 0;

    //methods for upgrades
    public int UpgradeDamage()
    {
        int upCost = 0;
        if (damageUpgradeLevel < 5)
        {
            damageUpgradeLevel++;
            damage_value += (int)(damage_value * increase_damage_factor * damageUpgradeLevel); //each subsequent level is a higher percentage change
            upCost = damageUpgradeLevel * 50;
            cost += upCost;
        }
        return upCost;
    }

    public int UpgradeRange()
    {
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

    public int UpgradeSpeed()
    {
        int upCost = 0;
        if (speedUpgradeLevel < 5)
        {
            speedUpgradeLevel++;
            delay_value -= (delay_value * increase_speed_factor * speedUpgradeLevel);
            upCost += speedUpgradeLevel * 50;
            cost += upCost;
        }
        return upCost;
    }

    //default damage
    public int Upgrade1(int upgrade_val)
    {
        return UpgradeDamage();
    }
    public string Upgrade1Type()
    {
        return "damage increase";
    }
    public int NextUpgrade1Cost()
    {
        return (damageUpgradeLevel + 1) * 50;
    }
    public int Upgrade1Level()
    {
        return damageUpgradeLevel;
    }

    //default cooldown
    public int Upgrade2(double upgrade_val)
    {
        return UpgradeSpeed();
    }
    public string Upgrade2Type()
    {
        return "speed increase";
    }
    public int NextUpgrade2Cost()
    {
        return (speedUpgradeLevel + 1) * 50;
    }
    public int Upgrade2Level()
    {
        return speedUpgradeLevel;
    }

    //default range
    public int Upgrade3(float upgrade_val)
    {
        return UpgradeRange();
    }
    public string Upgrade3Type()
    {
        return "range increase";
    }
    public int NextUpgrade3Cost()
    {
        return (rangeUpgradeLevel + 1) * 50;
    }
    public int Upgrade3Level()
    {
        return rangeUpgradeLevel;
    }



    //update collider radius
    public void SetRange(float range)
    {
        CapsuleCollider capsule = GetComponent<CapsuleCollider>();
        capsule.radius = range;
    }

    //sell value
    public int getSellValue()
    {
        return (int)(cost * .65);
    }


}
