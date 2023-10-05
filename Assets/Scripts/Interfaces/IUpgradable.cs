using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public  interface IUpgradable {
    

    //upgrades return cost

    //default damage
public int Upgrade1(int upgrade_val);
public string Upgrade1Type();
public int NextUpgrade1Cost();
public int Upgrade1Level();

    //default cooldown
public int Upgrade2(double upgrade_val);
public string Upgrade2Type();
public int NextUpgrade2Cost();
public int Upgrade2Level();

    //default range
public int Upgrade3(float upgrade_val);
public string Upgrade3Type();
public int NextUpgrade3Cost();
public int Upgrade3Level();

public int getSellValue();

}

