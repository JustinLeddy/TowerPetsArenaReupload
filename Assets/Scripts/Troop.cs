using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

//MonoBehaviour to attach to Troop objects, but complicated(though hopefully easier to relate back to game)
public class Troop : MonoBehaviour, IComparable<Troop>
{


    //int target_priority = 0;
    TroopObject thisTroop;

    void Start() {
        thisTroop = new TroopObject(0);
    }


    /**Troop(int priority) {
        thisTroop = this;
    }*/


    public Troop GetTroop() {
        print("getting troop");
        return this;
    } 


    //Below if all troop done in this class

     int target_priority;

   

    public int getPriority() {
        return target_priority = 0;
    }


    public int CompareTo(Troop other) {

        if(other == null) return 1; // higher priority than nothing

        if(other.target_priority > target_priority) return -1; //lower priority than large number

        if(other.target_priority < target_priority) return 1; //this is larger

        return 0; //same priority
    }
}

    