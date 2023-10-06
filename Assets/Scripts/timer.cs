using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class timer : MonoBehaviour
{


    GameObject[] trainings;
    GameObject[] buildings;
    //starting timer value
    [SerializeField] float startTime;

    //current Time
    float currentTime;

    string[] phases = { "Building", "Training", "Battle" };
    //How many times the timer has started
    int timerStarted = 0;
    //UI text
    [SerializeField] TMP_Text timerText;
    [SerializeField] TMP_Text phaseText;

    //References to Building Phase objects
    [SerializeField] GameObject outlineSelection;
    [SerializeField] GameObject towerPanel;

    // Start is called before the first frame update
    void Start()
    {
        //gets all training phase objects
        buildings = GameObject.FindGameObjectsWithTag("Building");
        trainings = GameObject.FindGameObjectsWithTag("Training");
        currentTime = startTime;
        foreach (GameObject o in GameObject.FindGameObjectsWithTag("Training"))
        {
            o.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        bool phaseChanged = false;
        currentTime -= Time.deltaTime;
        if (currentTime <= 0)
        {
            currentTime = startTime;
            timerStarted++;
            phaseChanged = true;
        }
        timerText.text = currentTime.ToString("f2");
        phaseText.text = phases[timerStarted % 3];
        if (phaseChanged)
        {
            //if we are now in training phase
            if (timerStarted % 3 == 1)
            {
                foreach (GameObject o in trainings)
                {
                    o.SetActive(true);
                }
                foreach (GameObject o in GameObject.FindGameObjectsWithTag("Building"))
                {
                    o.SetActive(false);
                }

                //Disable Upgrading and Selling
                Button[] buttons = towerPanel.GetComponentsInChildren<Button>();
                foreach (var b in buttons)
                {
                    b.interactable = false;
                }
            }
            //if we are now in the building phase
            else if (timerStarted % 3 == 0)
            {
                foreach (GameObject o in buildings)
                {
                    o.SetActive(true);
                }
                foreach (GameObject o in GameObject.FindGameObjectsWithTag("Training"))
                {
                    o.SetActive(false);
                }

                //Enable Upgrading and Selling
                Button[] buttons = towerPanel.GetComponentsInChildren<Button>();
                foreach (var b in buttons)
                {
                    b.interactable = true;
                }
            }
            //if we are now in the battle phase
            else if (timerStarted % 3 == 2)
            {
                //set the phase text
                foreach (GameObject o in GameObject.FindGameObjectsWithTag("Training"))
                {
                    o.SetActive(false);
                }
                foreach (GameObject o in GameObject.FindGameObjectsWithTag("Building"))
                {
                    o.SetActive(false);
                }
            }
        }
    }

    public int GetPhase()
    {
        return timerStarted % 3;
    }
}
