using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public  interface IUpgradable {
    
    //default damage
public void Upgrade1(int upgrade_val);
public string Upgrade1Type();

    //default cooldown
public void Upgrade2(double upgrade_val);
public string Upgrade2Type();

    //default range
public void Upgrade3(float upgrade_val);
public string Upgrade3Type();
}
