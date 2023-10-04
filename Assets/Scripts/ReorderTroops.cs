using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReorderTroops : MonoBehaviour
{
    private bool selected = false;
    void Update()
    {
        if (selected)
        {
            if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            {
                moveTroopUp();
            }
            if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            {
                moveTroopDown();
            }
        }
    }
    public void troopSelected()
    {
        if (selected)
        {
            selected = false;
        }
        else
        {
            selected = true;
        }
    }
    public void moveTroopUp()
    {
        if (this.gameObject.transform.GetSiblingIndex() > 0)
        {
            this.gameObject.transform.SetSiblingIndex(this.gameObject.transform.GetSiblingIndex() - 1);
        }
    }
    public void moveTroopDown()
    {
        if (this.gameObject.transform.GetSiblingIndex() < this.gameObject.transform.parent.childCount)
        {

            this.gameObject.transform.SetSiblingIndex(this.gameObject.transform.GetSiblingIndex() + 1);
        }
    }
}
