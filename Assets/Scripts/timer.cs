using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class timer : MonoBehaviour
{ 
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
    currentTime = startTime;

}

// Update is called once per frame
void Update()
{
        currentTime -= Time.deltaTime;
        if (currentTime <= 0)
        {
            currentTime = startTime;
            timerStarted++;
        }
        timerText.text = currentTime.ToString("f2");
        phaseText.text = phases[timerStarted % 3];
}
}
