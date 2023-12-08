using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Photon.Pun;
using Unity.Mathematics;
using Photon.Pun.UtilityScripts;
using ExitGames.Client.Photon.StructWrapping;

//MonoBehaviour to attach to Troop objects, but complicated(though hopefully easier to relate back to game)
public class Troop : MonoBehaviourPun, IComparable<Troop>
{
    //Public fields
    public PlayerVariables playerVariables;

    //Troop Fields
    [SerializeField] int hp = 100;
    public int attackDamage = 1;
    public int cost = 10;
    private int maxhp; //set in start function to match hp

    //Movement Fields
    public string pathTag;
    public float speed = 1.0f;

    private Waypoints path;
    private int waypointIndex = 0;

    //Damage/Targeting Fields
    GameObject damage_display;
    int target_priority = 0;
    private float show_damaged_time_start = -0.4f;
    private float show_death_time_start = 100.0f;
    [SerializeField] float damage_display_duration = .35f;
    [SerializeField] float death_display_duration = 3.2f;
    [SerializeField] public bool isStealthy = false;
    //Status Fields
    bool slowed = false;
    float original_speed;


    //Accessor Methods

    //gets this troops priority value
    public int getPriority()
    {
        return target_priority;
    }

    public Troop GetTroop()
    {
        Debug.Log("getting troop " + this.name);
        return this;
    }

    public int GetHealth()
    {
        return hp;
    }

    public bool isSlowed()
    {
        return slowed;
    }

        //Used by buffing troop upon troop entering range
    public void BuffTroop(int amount) {
        attackDamage += amount;
    }

        //Used by buffing troop upon troop leaving range
    public void RemoveBuff(int amount) {
        attackDamage -= amount;
    }

    //returns boolean: troop died
    public bool SetHealth(int new_health)
    {
        hp = new_health;
        if (hp <= 0)
        {
            TroopDeath(2.5f);
            return true; //dead
        }
        return false; //alive
    }


    //Helper Methods

    //compares troop priorities
    public int CompareTo(Troop other)
    {

        if (other == null) return 1; // higher priority than nothing

        if (other.target_priority > target_priority) return -1; //lower priority than large number

        if (other.target_priority < target_priority) return 1; //this is larger

        return 0; //same priority
    }

    //returns boolean: troop died
    public bool DamageTroop(int damage)
    {
        bool died = SetHealth(hp - damage);
        if (!died) ShowTheDamage();
        //if(died) TroopDeath(); (called in sethealth)
        return died;
    }

    //returns int: resulting hp
    public int HealTroop(int amount)
    {
        int result_hp = hp + amount;
        if (result_hp > maxhp)
        {
            SetHealth(maxhp);
            return maxhp;
        }
        SetHealth(result_hp);
        return result_hp;
    }

    //slows the speed of the troop by specified factor
    public float InflictSlow(float slow_factor)
    {
        speed = speed * slow_factor;
        slowed = true;
        return slow_factor;
    }

    //Resets the troops speed to their original speed
    public float ReturnSpeed()
    {
        speed = original_speed;
        slowed = false;
        return speed;
    }

    //Damage affecting visuals and movement
    public void ShowTheDamage()
    {
        print("damage shown");
        damage_display.GetComponent<Renderer>().enabled = true;
        show_damaged_time_start = Time.time;
    }

    //disables damage display
    public void DisableDamageDisplay()
    {
        damage_display.GetComponent<Renderer>().enabled = false;
    }

    [PunRPC]
    public void TroopDeath(float launch_factor)
    {
        AudioSource source = gameObject.GetComponent<AudioSource>();
        source.Play();
        print("Dead troop");
        //InflictSlow(0);
        this.gameObject.GetComponent<Rigidbody>().AddForce(launch_factor, launch_factor * 5, launch_factor, ForceMode.Impulse);
        show_death_time_start = Time.time;//set time for cleanup
    }

    [PunRPC]
    public void RemoveDead()
    {
        if (GetHealth() <= 0)
        {
            //this.gameObject.transform.position = new Vector3(500, 500, 500); //Warp dead troop
            Debug.Log(this.name + " died.");
            PhotonNetwork.Destroy(gameObject); //remove object
        }
    }

    //A
    void Start()
    {
        playerVariables = GameObject.Find("PlayerVariables").GetComponent<PlayerVariables>();
        path = GameObject.FindGameObjectWithTag(pathTag).GetComponent<Waypoints>();
        Debug.LogFormat("Troop: {0} is proceeding along path {1}", this.name, path.name);
        maxhp = hp;
        damage_display = this.gameObject.transform.GetChild(0).gameObject;
        damage_display.GetComponent<Renderer>().enabled = false;
        //print("Damage Display:");
        //print(damage_display);
        original_speed = speed;
        transform.position = path.waypoints[waypointIndex].position;
    }

    void Update()
    {

        //moves the troop along its path
        transform.position = Vector3.MoveTowards(transform.position, path.waypoints[waypointIndex].position, speed * Time.deltaTime);

        Vector3 dir = path.waypoints[waypointIndex].position - transform.position;
        float angle = Mathf.Atan2(dir.y,dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle,Vector3.forward);
        
        //checks if we've reached a waypoint, if so, go to the next one
        if (Vector3.Distance(transform.position, path.waypoints[waypointIndex].position) < 0.1f)
        {
            if (waypointIndex < path.waypoints.Length - 1)
            {
                waypointIndex++;
            }
            else
            {
                //damage health based on total attack

                print("before attack");
                print(playerVariables.health);
                playerVariables.health = playerVariables.health - this.attackDamage;
                print("after attack");
                print(playerVariables.health);    

                //if its mine, we kill it
                if(gameObject.GetComponent<PhotonView>().IsMine) {
                    PhotonNetwork.Destroy(gameObject);
                } else {
                    //if its not mine, we tell others to kill it
                    gameObject.GetPhotonView().RPC("remoteKillTroop", RpcTarget.Others);
                }
            }
        }

        //checks if the troop's hp is at 0, if so, delete the mofo  ()
        if (this.SetHealth(hp))
        {
            //Destroy(gameObject); too soon - need to leave area before destruct to preserve integrity of targeting - place in RemoveDead()
        }

        //reset damage_shown to neutral state
        if (Time.time >= show_damaged_time_start + damage_display_duration)
        {
            DisableDamageDisplay();
        }
        if (Time.time >= show_death_time_start + death_display_duration)
        {
            RemoveDead();
        }
    }

    [PunRPC]
    public void remoteKillTroop() {
        if(gameObject.GetPhotonView().IsMine) {
            TroopDeath(2.5f);
            RemoveDead();
        }
    }

}
