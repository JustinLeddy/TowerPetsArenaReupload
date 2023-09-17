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

    //How many times the timer has started
    int timerStarted = 0;

    //UI text
[SerializeField] TMP_Text timerText;

// Start is called before the first frame update
void Start()
{
    currentTime = startTime;

}

// Update is called once per frame
void Update()
{

    if (Input.GetKeyDown(KeyCode.Space)){
        timerStarted++;
    }

    if (timerStarted > 0)
    {
        currentTime -= Time.deltaTime;
        if (currentTime <= 0)
        {
            currentTime = startTime;
            timerStarted = 0;
        }
        timerText.text = currentTime.ToString("f2");
    }
}
}
