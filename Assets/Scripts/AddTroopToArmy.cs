using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class AddTroopToArmy : MonoBehaviour
{
    [SerializeField] private Transform m_ContentContainer;
    [SerializeField] private GameObject m_ItemPrefab;
    [SerializeField] private string troopName;
    [SerializeField] private int troopCost;
    [SerializeField] public PlayerVariables playerVariables;


    void Update()
    {
    }
    public void ButtonPressed()
    {
        if (playerVariables.resources >= troopCost)
        {
            var item_go = Instantiate(m_ItemPrefab);
            // do something with the instantiated item -- for instance
            item_go.gameObject.name = troopName;
            item_go.GetComponentInChildren<TextMeshProUGUI>().text = troopName;
            //parent the item to the content container
            item_go.transform.SetParent(m_ContentContainer);
            //reset the item's scale -- this can get munged with UI prefabs
            item_go.transform.localScale = Vector2.one;
            Variables.Object(item_go).Set("Cost", troopCost);
            playerVariables.AddResources(-1 * troopCost);
            playerVariables.playerArmy.Add(item_go);
        }


    }
}