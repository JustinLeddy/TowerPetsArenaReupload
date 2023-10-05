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
}
