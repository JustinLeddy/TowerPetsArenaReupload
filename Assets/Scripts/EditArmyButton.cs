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
    public GameObject armyUnitScroller;
    // Start is called before the first frame update
    void Start()
    {
        armyBuilderPanel.SetActiveRecursively(false);
        armyUnitScroller.SetActiveRecursively(false);
    }
    void Update()
    {
        if (editArmyButton.active == false)
        {
            armyBuilderPanel.SetActiveRecursively(false);
            armyUnitScroller.SetActiveRecursively(false);
        }
    }

    [System.Obsolete]
    public void buttonPressed()
    {
        if (armyBuilderPanel.active == false)
        {
            armyBuilderPanel.SetActiveRecursively(true);
        }
        else
        {
            armyBuilderPanel.SetActiveRecursively(false);
        }

    }
}
