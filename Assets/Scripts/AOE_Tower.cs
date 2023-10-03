using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AOE_Tower : MonoBehaviour
{
    public int damageUpgradeLevel = 0;
    public int speedUpgradeLevel = 0;

    public int rangeUpgradeLevel = 0;
    public float range = 3.0f;
    public float attackCooldown = 1.0f;
    public int damage = 10;
    private float lastAttackTime = 0.0f;

    public int cost = 80;
    private void Update()
    {
        // Check if it's time to attack
        if (Time.time - lastAttackTime >= attackCooldown)
        {
            // Detect enemies within range
            Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, range);

            foreach (Collider2D enemy in enemies)
            {
                // Deal AOE damage to enemies within AOE_Radius
                if (Vector2.Distance(transform.position, enemy.transform.position) <= range)
                {
                    enemy.GetComponent<Enemy>().TakeDamage(damage);
                }
            }

            lastAttackTime = Time.time;
        }
    }

    public void UpgradeDamage()
    {
        if (damageUpgradeLevel < 5)
        {
            damageUpgradeLevel++;
            damage += (int)(damage * 0.05f * damageUpgradeLevel);
            cost += damageUpgradeLevel * 50;
        }
    }

    public void UpgradeRange()
    {
        if (rangeUpgradeLevel < 5)
        {
            rangeUpgradeLevel++;
            range += (int)(range * 0.05f * rangeUpgradeLevel);
            cost += rangeUpgradeLevel * 50;
        }
    }

    public void UpgradeSpeed()
    {
        if (speedUpgradeLevel < 5)
        {
            speedUpgradeLevel++;
            attackCooldown -= (int)(attackCooldown * 0.05f * speedUpgradeLevel);
            cost += speedUpgradeLevel * 50;
        }
    }

    public float getSellValue() {
        return (int) cost * .65;
    }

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
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, AOE_Radius);
    }
}
