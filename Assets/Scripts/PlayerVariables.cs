using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
/*
 * 
 * Contains global variables for the player
 * 
 * */
public class PlayerVariables : MonoBehaviour
{
    [SerializeField]
    public ArrayList playerTowers = new ArrayList();
    [SerializeField]
    public ArrayList playerArmy = new ArrayList();
    [SerializeField]
    public int resources { get; set; } = 300;
    [SerializeField]
    public int health {get; set;} = 100;
    [SerializeField]
    public int income {get; set;} = 200;

    public int cameraNumber;
    private List<IEffectTrigger> resource_towers = new List<IEffectTrigger>();

    private string nickname;
    public string getPlayer() {
        if (nickname == null) return "error";
        return nickname;
    }
    public void assignPlayerName(string user) {
        nickname = user;
    }


    [SerializeField]
    private GameObject goldCounter;
    [SerializeField]
    private TMP_Text incomeCounter;

    public void UpdateIncome()
    {
        incomeCounter.text = "" + income;
    }
    public void AddResources(int amount)
    {
        resources += amount;
        goldCounter.GetComponentInChildren<GoldCounter>().UpdateDisplay();
    }


    public void AddToTowers(GameObject tower) {
        playerTowers.Add(tower);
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


    private void PopulateToGrid() {
        
    }

//update - to be used in RPC
    public void SetTowers(ArrayList towers) {
        //set arraylist
        playerTowers = towers;
        //update grid and things (complicated)
    }

    public void SetArmy(ArrayList troops) {
        playerArmy = troops;
    }



}
