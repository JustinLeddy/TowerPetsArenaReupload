using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class timer : MonoBehaviour
{


    GameObject[] trainings;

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
    // Start is called before the first frame update
    void Start()
    {
        //gets all training phase objects
        trainings = GameObject.FindGameObjectsWithTag("Training");
        Debug.Log(trainings.ToString());
        currentTime = startTime;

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
        //if we are in training phase
        if (phaseChanged && timerStarted % 3 == 1)
        {
            foreach (GameObject o in trainings)
            {
                o.SetActiveRecursively(true);
            }
        }
        else if (timerStarted % 3 != 1)
        {
            foreach (GameObject o in GameObject.FindGameObjectsWithTag("Training"))
            {
                o.SetActiveRecursively(false);
            }
        }
    }
}
