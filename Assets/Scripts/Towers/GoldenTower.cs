using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class GoldenTower : MonoBehaviour, IEffectTrigger
{

    PlayerVariables player; 
    [SerializeField] int resource_gain = 80;

    public GameObject ResourceTextPrefab;

    public Camera mainCamera;


    //call at correct phase transition - Store all GoldenTowers a player owns to do this
    public void effect(){
         //ToDo: add resource
        player.AddResources(resource_gain);

         // Instantiate the text object above the tower
       /*  Vector3 screenPoint = mainCamera.WorldToScreenPoint(transform.position);

        GameObject resourceTextObject = Instantiate(ResourceTextPrefab, screenPoint, Quaternion.identity);
        Text resourceText = resourceTextObject.GetComponent<Text>();
        resourceText.text = "+" + resource_gain; // Display the amount as a positive value

        // Destroy the text object after a brief duration
        Destroy(resourceTextObject, 2f); // Change 2f to the duration you desire */
    }

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectsWithTag("Player")[0].GetComponent<PlayerVariables>();
        player.Add_Resource_Tower(this);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
