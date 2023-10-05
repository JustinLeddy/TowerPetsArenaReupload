using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

//MonoBehaviour to attach to Troop objects, but complicated(though hopefully easier to relate back to game)
public class Troop : MonoBehaviour, IComparable<Troop>
{
    //Public fields
    [SerializeField]
    public PlayerVariables playerVariables;

    //Troop Fields
    [SerializeField] int hp = 100;
    public int attackDamage = 1;


    //Movement Fields
    public float speed = 1.0f;
    private Waypoints path;
    private int waypointIndex = 0;

    //Damage/Targeting Fields
    GameObject damage_display; 
    int target_priority = 0;
    private float show_damaged_time_start = -0.4f; 
    [SerializeField] float damage_display_duration = .35f; 

    //Status Fields
    bool slowed = false;
    float original_speed;

    //Accessor Methods

    //gets this troops priority value
    public int getPriority() {
        return target_priority;
    }
    
    public Troop GetTroop() {
        print("getting troop");
        return this;
    }  

    public int GetHealth() {
        return hp;
    }
    
    public bool isSlowed() {
        return slowed;
    }

    //returns boolean: troop died
    public bool SetHealth(int new_health) {
        hp = new_health;
        if(hp <= 0) return true; //dead
        //ShowTheDamage();
        return false; //alive
    }


    //Helper Methods

    //compares troop priorities
    public int CompareTo(Troop other) {

        if(other == null) return 1; // higher priority than nothing

        if(other.target_priority > target_priority) return -1; //lower priority than large number

        if(other.target_priority < target_priority) return 1; //this is larger

        return 0; //same priority
    }

    //returns boolean: troop died
    public bool DamageTroop(int damage) {
        return SetHealth(hp - damage);
    }

    //slows the speed of the troop by specified factor
    public float InflictSlow(float slow_factor) {
        speed = speed * slow_factor;
        slowed = true;
        return slow_factor;
    }

    //Resets the troops speed to their original speed
    public float ReturnSpeed() {
        speed = original_speed;
        slowed = false;
        return speed;
    }

    //Damage affecting visuals and movement
    public void ShowTheDamage() {
        damage_display.GetComponent<MeshRenderer>().enabled=true;
        show_damaged_time_start = Time.time;
    }

    //disables damage display
    public void DisableDamageDisplay() {
        GameObject damage_display = this.gameObject.transform.GetChild(0).gameObject;
        damage_display.GetComponent<MeshRenderer>().enabled=false;
    }
  
    

    //A
    void Start(){
        //damage_display = this.gameObject.transform.GetChild(0).gameObject;
        //print("Damage Display:");
        //print(damage_display);
        original_speed = speed;

        //check the path the troop belongs to
        path = GameObject.FindGameObjectWithTag("PathToPlayer").GetComponent<Waypoints>();
    }
    
    void Update() {

        //moves the troop along its path
        transform.position = Vector3.MoveTowards(transform.position, path.waypoints[waypointIndex].position, speed * Time.deltaTime);
        
        if(Vector3.Distance(transform.position, path.waypoints[waypointIndex].position) < 0.1f) {
            if(waypointIndex < path.waypoints.Length - 1) {
                waypointIndex++;
            } else {
                //TODO: add damage to base health upon reaching the base 
                //(Dont think they should just sit and attack)
                
                
                Destroy(gameObject);
            }
        }
        
        //reset damage_shown to neutral state
        if (Time.time >= show_damaged_time_start + damage_display_duration) {
            //DisableDamageDisplay();
        }
    }


    
}
