using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class OutlineSelection : MonoBehaviour
{
    private Transform highlight;
    public Transform selection;
    private RaycastHit raycastHit;
    [SerializeField]
    private Color outlineColor;

    [SerializeField]
    private GameObject towerPanel;

    private void Start()
    {
        towerPanel.SetActive(false);
    }

    void Update()
    {
        // Highlight
        if (highlight != null)
        {
            highlight.gameObject.GetComponent<Outline>().enabled = false;
            highlight = null;
        }
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (!EventSystem.current.IsPointerOverGameObject() && Physics.Raycast(ray, out raycastHit, Mathf.Infinity, 31, QueryTriggerInteraction.Ignore)) //Make sure you have EventSystem in the hierarchy before using EventSystem
        {
            highlight = raycastHit.transform;
            if (highlight.CompareTag("Selectable") && highlight != selection)
            {
                if (highlight.gameObject.GetComponent<Outline>() != null)
                {
                    highlight.gameObject.GetComponent<Outline>().enabled = true;
                }
                else
                {
                    Outline outline = highlight.gameObject.AddComponent<Outline>();
                    outline.enabled = true;
                    //highlight.gameObject.GetComponent<Outline>().OutlineColor = outlineColor;
                    highlight.gameObject.GetComponent<Outline>().OutlineColor = new Color(outlineColor.r, outlineColor.g, outlineColor.b);
                    highlight.gameObject.GetComponent<Outline>().OutlineWidth = 7.0f;
                }
            }
            else
            {
                highlight = null;
            }
        } else
        {
            return;
        }

        // Selection
        if (Input.GetMouseButtonDown(0))
        {
            //print(highlight);
            //if (highlight && highlight.gameObject.layer == 5)
            //{
            //    return;
            //}
            
            if (highlight)
            {
                if (selection != null)
                {
                    selection.gameObject.GetComponent<Outline>().enabled = false;
                }
                selection = raycastHit.transform;
                selection.gameObject.GetComponent<Outline>().enabled = true;
                highlight = null;
            }
            else
            {
                if (selection)
                {
                    selection.gameObject.GetComponent<Outline>().enabled = false;
                    selection = null;
                }
            }
            SelectTower();
        }
    }

    public void SelectTower()
    {
        if (selection == null)
        {
            towerPanel.SetActive(false);
            return;
        }

        GameObject tower = selection.gameObject;
        TextMeshProUGUI text = towerPanel.GetComponentInChildren<TextMeshProUGUI>();
        text.SetText(tower.name);
        towerPanel.SetActive(true);
    }

    public void DisableTowerPanel()
    {
        towerPanel.SetActive(false);
    }
}
