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
    public int resources { get; set; } = 300;

    [SerializeField]
    private GameObject goldCounter;

    public void AddResources(int amount)
    {
        resources += amount;
        goldCounter.GetComponentInChildren<GoldCounter>().UpdateDisplay();
    }
}
