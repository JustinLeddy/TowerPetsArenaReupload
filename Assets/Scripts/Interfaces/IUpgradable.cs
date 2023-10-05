using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public  interface IUpgradable {
    

    //upgrades return cost

    //default damage
public int Upgrade1(int upgrade_val);
public string Upgrade1Type();

    //default cooldown
public int Upgrade2(double upgrade_val);
public string Upgrade2Type();

    //default range
public int Upgrade3(float upgrade_val);
public string Upgrade3Type();
}
