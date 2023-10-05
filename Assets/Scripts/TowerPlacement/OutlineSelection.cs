using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;

public class OutlineSelection : MonoBehaviour
{
    private Transform highlight;
    public Transform selection;
    private RaycastHit raycastHit;
    [SerializeField]
    private Color outlineColor;

    [SerializeField]
    private GameObject upgradeSellPanel;
    [SerializeField]
    private PlayerVariables playerVariables;

    private void Start()
    {
        upgradeSellPanel.SetActive(false);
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
            upgradeSellPanel.SetActive(false);
            return;
        }

        UpdateUpgradePanel();
        upgradeSellPanel.SetActive(true);
    }

    public void DisableTowerPanel()
    {
        upgradeSellPanel.SetActive(false);
    }

    public void UpdateUpgradePanel()
    {
        GameObject tower = selection.gameObject;
        TextMeshProUGUI text = upgradeSellPanel.GetComponentInChildren<TextMeshProUGUI>();
        text.SetText(tower.name);
        Transform upRow1 = upgradeSellPanel.transform.GetChild(2).GetChild(0);
        Transform upRow2 = upgradeSellPanel.transform.GetChild(2).GetChild(1);
        Transform upRow3 = upgradeSellPanel.transform.GetChild(2).GetChild(2);
        Transform sellRow = upgradeSellPanel.transform.GetChild(3);

        IUpgradable upgradeScript = tower.transform.parent.GetChild(1).GetComponent<IUpgradable>();
        if (upgradeScript != null)
        {
            upRow1.GetChild(0).GetComponent<TextMeshProUGUI>().SetText(upgradeScript.Upgrade1Type());
            upRow2.GetChild(0).GetComponent<TextMeshProUGUI>().SetText(upgradeScript.Upgrade2Type());
            upRow3.GetChild(0).GetComponent<TextMeshProUGUI>().SetText(upgradeScript.Upgrade3Type());

            upRow1.GetChild(1).GetComponent<TextMeshProUGUI>().SetText("Lvl: " + upgradeScript.Upgrade1Level() + "/5");
            upRow2.GetChild(1).GetComponent<TextMeshProUGUI>().SetText("Lvl: " + upgradeScript.Upgrade2Level() + "/5");
            upRow3.GetChild(1).GetComponent<TextMeshProUGUI>().SetText("Lvl: " + upgradeScript.Upgrade3Level() + "/5");

            upRow1.GetChild(2).GetComponentInChildren<TextMeshProUGUI>().SetText("$" + upgradeScript.NextUpgrade1Cost());
            upRow2.GetChild(2).GetComponentInChildren<TextMeshProUGUI>().SetText("$" + upgradeScript.NextUpgrade2Cost());
            upRow3.GetChild(2).GetComponentInChildren<TextMeshProUGUI>().SetText("$" + upgradeScript.NextUpgrade3Cost());

            upRow1.GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
            upRow1.GetChild(2).GetComponent<Button>().onClick.AddListener(() => { 
                if (playerVariables.resources >= upgradeScript.NextUpgrade1Cost())
                {
                    playerVariables.AddResources(-upgradeScript.NextUpgrade1Cost());
                    upgradeScript.Upgrade1(0);
                    UpdateUpgradePanel();
                }
            });
            upRow2.GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
            upRow2.GetChild(2).GetComponent<Button>().onClick.AddListener(() => {
                if (playerVariables.resources >= upgradeScript.NextUpgrade2Cost())
                {
                    playerVariables.AddResources(-upgradeScript.NextUpgrade2Cost());
                    upgradeScript.Upgrade2(0);
                    UpdateUpgradePanel();
                }
            });
            upRow3.GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
            upRow3.GetChild(2).GetComponent<Button>().onClick.AddListener(() => {
                if (playerVariables.resources >= upgradeScript.NextUpgrade3Cost())
                {
                    playerVariables.AddResources(-upgradeScript.NextUpgrade3Cost());
                    upgradeScript.Upgrade3(0);
                    UpdateUpgradePanel();
                }
            });

            sellRow.GetChild(0).GetComponent<TextMeshProUGUI>().SetText("$" + upgradeScript.getSellValue());
        }
    }
}
