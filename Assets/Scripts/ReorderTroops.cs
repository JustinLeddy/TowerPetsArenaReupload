using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ReorderTroops : MonoBehaviour
{
    [SerializeField] public PlayerVariables playerVariables;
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
            if (Input.GetKeyDown(KeyCode.Delete) || Input.GetKeyDown(KeyCode.Backspace))
            {
                sellTroop();
            }
        }
    }
    public void troopSelected()
    {
        if (selected)
        {
            selected = false;
            this.gameObject.GetComponent<Image>().color = Color.white;
        }
        else
        {
            selected = true;
            this.gameObject.GetComponent<Image>().color = Color.magenta;
        }
    }
    public void sellTroop()
    {
        playerVariables.AddResources((int)Variables.Object(this.gameObject).Get("Cost"));
        playerVariables.playerArmy.RemoveAt(this.gameObject.transform.GetSiblingIndex());
        Destroy(this.gameObject);
    }
    public void moveTroopUp()
    {
        if (this.gameObject.transform.GetSiblingIndex() > 0)
        {
            Swap(playerVariables.playerArmy, this.gameObject.transform.GetSiblingIndex(), this.gameObject.transform.GetSiblingIndex() - 1);
            this.gameObject.transform.SetSiblingIndex(this.gameObject.transform.GetSiblingIndex() - 1);
        }
    }
    public void moveTroopDown()
    {
        if (this.gameObject.transform.GetSiblingIndex() < this.gameObject.transform.parent.childCount)
        {
            Swap(playerVariables.playerArmy, this.gameObject.transform.GetSiblingIndex(), this.gameObject.transform.GetSiblingIndex() + 1);
            this.gameObject.transform.SetSiblingIndex(this.gameObject.transform.GetSiblingIndex() + 1);
        }
    }
    private void Swap(ArrayList list, int i, int j)
    {
        object temp = list[i];
        list[i] = list[j];
        list[j] = temp;
    }
}
