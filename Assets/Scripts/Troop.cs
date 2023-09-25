using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Troop : MonoBehaviour
{
    public float speed;
    private Waypoints path;
    private int waypointIndex = 0;
    void Start(){
        path = GameObject.FindGameObjectWithTag("Waypoints").GetComponent<Waypoints>();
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
    }


}
