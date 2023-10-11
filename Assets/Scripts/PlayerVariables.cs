using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
/*
 * 
 * Contains global variables for the player
 * 
 * */
public class PlayerVariables : MonoBehaviour
{
    [SerializeField]
    public ArrayList playerArmy = new ArrayList();
    [SerializeField]
    public int resources { get; set; } = 300;
    [SerializeField]
    public int health {get; set;} = 100;

    private List<IEffectTrigger> resource_towers = new List<IEffectTrigger>();

    [SerializeField]
    private GameObject goldCounter;

    public void AddResources(int amount)
    {
        resources += amount;
        goldCounter.GetComponentInChildren<GoldCounter>().UpdateDisplay();
    }


    public void SubtractResources(int amount)
    {
        resources -= amount;
        goldCounter.GetComponentInChildren<GoldCounter>().UpdateDisplay();
    }
    public void Add_Resource_Tower(IEffectTrigger tower) {
        print("Gold Tower added");
        resource_towers.Add(tower);
    }

    public void Remove_Resource_Tower(IEffectTrigger tower) {
        resource_towers.Remove(tower);
    }

    public List<IEffectTrigger> GetResourceTowers() {
        return resource_towers;
    }

    public void CollectResourcesFromTowers() {
        print("Collections");
        foreach (IEffectTrigger tower in resource_towers) {
            tower.effect();
            print(resources);
        }
    }

}
