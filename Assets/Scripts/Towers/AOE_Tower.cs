using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AOE_Tower : MonoBehaviour, IUpgradable, ISupportable, IPossessed
{
    private PlayerVariables owner;

    public int damageUpgradeLevel = 0;
    public int speedUpgradeLevel = 0;

    public int rangeUpgradeLevel = 0;
    public float range = 3.0f;
    public float attackCooldown = 1.0f;
    public int damage = 100;
    private float lastAttackTime = 0.0f;

    //Support tower enabling - Ben
    //support tower fields
        //values chosen for clarity of effect, not gameplay balance
        bool support = false;
    [SerializeField] int damage_support_buff = 250;
    [SerializeField] double cooldown_support_reduction_factor = .5f;
    [SerializeField] float range_support_multiplier = 1;


    public int cost = 80;
    // Check if it's time to attack

    private void Start() {
        SetOwner(GamestateOperations.GetLocalPlayerVar().GetComponent<PlayerVariables>()); //sets owner, used to only target opponent troops
    } 

    private void Update() {
        //Time to attack (+support cooldown reduction)
        if (Time.time - lastAttackTime >= attackCooldown || (Time.time - lastAttackTime >= attackCooldown * cooldown_support_reduction_factor && support)) {
    
        // Detect enemies within range using 3D colliders
            Collider[] enemies = Physics.OverlapSphere(transform.position, range);

            foreach (Collider enemyCollider in enemies)
            {
            // Ensure the collider is an enemy and within the desired range
                if (enemyCollider.CompareTag("Troop") && IsWithin2DRadius(transform.position, enemyCollider.transform.position, range))
                {
                // Deal AOE damage to enemies within the 2D range
                    //added support buff
                    Troop attacker = enemyCollider.gameObject.GetComponent<Troop>();
                    //enemyCollider is a troop, and it is targeting the owner of this tower 
                    if(attacker != null && attacker.playerVariables == owner) {
                        if(support) enemyCollider.GetComponent<Troop>().DamageTroop(damage + damage_support_buff);
                        if(!support) enemyCollider.GetComponent<Troop>().DamageTroop(damage);
                        print("hit");
                        print(enemyCollider.GetComponent<Troop>().GetHealth());
                    }
                }
            }

            lastAttackTime = Time.time;
        }
    }


// Check if a point in 3D space is within a 2D radius (ignoring Y-axis)
private bool IsWithin2DRadius(Vector3 center, Vector3 point, float radius)
{
    // Ignore the Y-axis component for the distance check
    point.y = center.y;

    // Calculate the squared distance (ignoring Y-axis)
    float squaredDistance = (point - center).sqrMagnitude;

    // Check if the squared distance is within the squared radius
    return squaredDistance <= radius * radius;
}

    public int UpgradeDamage()
    {
        int upCost = 0;
        if (damageUpgradeLevel < 5)
        {
            damageUpgradeLevel++;
            damage += (int)(damage * 0.05f * damageUpgradeLevel);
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
            range += (int)(range * 0.05f * rangeUpgradeLevel);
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
            attackCooldown -= (attackCooldown * 0.5f * speedUpgradeLevel);
            upCost += speedUpgradeLevel * 50;
            cost += upCost;
        }
        return upCost;
    }

    //For Upgradable interface
            //default damage
public int Upgrade1(int upgrade_val){
    return UpgradeDamage();
}
public string Upgrade1Type(){
    return "damage increase";   
}
public int NextUpgrade1Cost(){
    return (damageUpgradeLevel+1) * 50;
}
public int Upgrade1Level() {
    return damageUpgradeLevel;
}

    //default cooldown
public int Upgrade2(double upgrade_val){
    return UpgradeSpeed();
}
public string Upgrade2Type(){
    return "speed increase";
}
public int NextUpgrade2Cost(){
    return (speedUpgradeLevel+1) * 50;
}
public int Upgrade2Level() {
    return speedUpgradeLevel;    
}

    //default range
public int Upgrade3(float upgrade_val) {
    return UpgradeRange();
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
        return (int)(cost * .65);
    }
//End of Upgradable interface

    public int getSpeedLevel() {
        return speedUpgradeLevel;
    }

    public int getDamageLevel() {
        return damageUpgradeLevel;
    }

    public int getRangeLevel() {
        return rangeUpgradeLevel;
    }

    public int getDamage () {
        return damage;
    }

    public float getRange() {
        return range;
    }

    public float getSpeed() {
        return attackCooldown;
    }

    private void OnDrawGizmosSelected()
    {
        // Draw attack range and AOE radius in the Unity editor
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, range);
    }

    //Ben = Support Tower functions
    public void ReceiveSupport(int level) {
        support = true;
    }

    public void LoseSupport() {
        support = false;
    }

    public void SetOwner(PlayerVariables player) {
        owner = player;
    }
}
