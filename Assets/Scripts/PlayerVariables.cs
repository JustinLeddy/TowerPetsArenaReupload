using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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
}
