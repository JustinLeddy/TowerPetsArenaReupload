using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class BuyTowersButton : MonoBehaviour
{
    public GameObject towerBuyingPanel;
    public GameObject buyTowersButton;
    public GameObject exitTowerBuyingButton;

    // Start is called before the first frame update
    void Start()
    {
        towerBuyingPanel.SetActiveRecursively(false);

    }
    void Update()
    {
        if (buyTowersButton.active == false)
        {
            towerBuyingPanel.SetActiveRecursively(false);
        }
    }


    public void buttonPressed()
    {
        if (towerBuyingPanel.active == false)
        {
            towerBuyingPanel.SetActiveRecursively(true);
        }
        else
        {
            towerBuyingPanel.SetActiveRecursively(false);
        }

    }
}
