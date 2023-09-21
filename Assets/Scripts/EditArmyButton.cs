using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class EditArmyButton : MonoBehaviour
{
    public GameObject armyBuilderPanel;
    public GameObject editArmyButton;
    public GameObject exitArmyBuilderButton;

    // Start is called before the first frame update
    void Start()
    {
        armyBuilderPanel.SetActive(false);
    }
    void Update()
    {

    }

    [System.Obsolete]
    public void buttonPressed()
    {
        if (armyBuilderPanel.active == false)
        {
            armyBuilderPanel.SetActive(true);
        }
        else
        {
            armyBuilderPanel.SetActive(false);
        }

    }
}
