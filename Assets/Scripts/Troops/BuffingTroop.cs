using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//If problems arise, look to Freeze tower for template
//Used Healing Troop for quick modification
public class BuffingTroop : MonoBehaviour
{

    [SerializeField] int buff_value = 1;
    [SerializeField] float range = 3.0f;

    
//Targeting feature        
    private List<Troop> target_list; 
    
    private void Start() {
        target_list = new List<Troop>();
        SetRange(range);
    }

    private void OnTriggerEnter(Collider other) {
        if(other.gameObject.CompareTag("Troop")) {
            print("Enter troop - Healing");
            try {
                Troop toBuff = other.gameObject.GetComponent<Troop>().GetTroop();
                target_list.Add(toBuff);      //adds to a list (list may be unnecessary)
                toBuff.BuffTroop(buff_value); //applies buff
            } catch {
                print("Troop tag - missing Troop class");
            }
        } 
    }

    //Remove Troops as Targets
    private void OnTriggerExit(Collider other) {
        if(other.gameObject.CompareTag("Troop")) {
            Troop toRemove = other.gameObject.GetComponent<Troop>().GetTroop();
            toRemove.RemoveBuff(buff_value);
            target_list.Remove(toRemove); //remove the exiting Troop from being targeted        
        }
    }

    public void SetRange(float range) {
        CapsuleCollider capsule = GetComponent<CapsuleCollider>();
        capsule.radius = range;
    }

}
