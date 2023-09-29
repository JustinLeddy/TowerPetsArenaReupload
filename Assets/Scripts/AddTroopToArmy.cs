using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AddTroopToArmy : MonoBehaviour
{
    [SerializeField] private Transform m_ContentContainer;
    [SerializeField] private GameObject m_ItemPrefab;
    [SerializeField] private string troopName;

    void Start()
    {

    }
    public void ButtonPressed()
    {
        var item_go = Instantiate(m_ItemPrefab);
        // do something with the instantiated item -- for instance
        item_go.GetComponentInChildren<TextMeshProUGUI>().text = troopName;
        //parent the item to the content container
        item_go.transform.SetParent(m_ContentContainer);
        //reset the item's scale -- this can get munged with UI prefabs
        item_go.transform.localScale = Vector2.one;
    }
}