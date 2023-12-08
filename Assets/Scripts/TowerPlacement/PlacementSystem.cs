using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Pun.UtilityScripts;
using UnityEngine;

public class PlacementSystem : MonoBehaviour
{
    public GameObject towerBuyingPanel;
    [SerializeField]
    private InputManager inputManager;
    [SerializeField]
    private Grid grid;

    [SerializeField]
    private ObjectsDatabaseSO database;

    [SerializeField]
    private GameObject gridVisualization;

    private GridData gridData;

    [SerializeField]
    private PreviewSystem preview;

    private Vector3Int lastDetectedPosition = Vector3Int.zero;

    [SerializeField]
    private PlayerVariables playerVariables;
    [SerializeField]
    private GameObject goldCounter;

    [SerializeField]
    private ObjectPlacer objectPlacer;

    [SerializeField]
    private GameObject outlineSelection;

    IBuildingState buildingState;

    private void Start()
    {
        StopPlacement();
        gridData = new GridData();
        gridVisualization.SetActive(false);
    }

    public void StartPlacement(string ID)
    {
        if (PhotonNetwork.LocalPlayer.GetPlayerNumber() == Int32.Parse(ID.Substring(1, 1)))
        {
            StopPlacement();
            outlineSelection.SetActive(false);
            gridVisualization.SetActive(true);
            buildingState = new PlacementState(Int32.Parse(ID.Substring(0, 1)),
                                               grid,
                                               preview,
                                               database,
                                               gridData,
                                               objectPlacer);
            inputManager.OnClicked += PlaceStructure;
            inputManager.OnExit += StopPlacement;
        }
    }

    public void StartRemoving()
    {
        StopPlacement();
        Transform tower = outlineSelection.GetComponent<OutlineSelection>().selection;
        Vector3Int gridPosition = grid.WorldToCell(tower.position);
        //Update resources
        playerVariables.resources += tower.parent.GetChild(1).GetComponent<IUpgradable>().getSellValue();
        goldCounter.GetComponentInChildren<GoldCounter>().UpdateDisplay();
        outlineSelection.GetComponent<OutlineSelection>().DisableTowerPanel();
        buildingState = new RemovingState(grid, preview, gridData, objectPlacer);
        buildingState.OnAction(gridPosition, playerVariables, goldCounter);
        StopPlacement();
    }

    private void PlaceStructure()
    {
        if (inputManager.IsPointerOverUI())
            return;
        Vector3 mousePosition = inputManager.GetSelectedMapPosition();
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);

        buildingState.OnAction(gridPosition, playerVariables, goldCounter);
    }

    //private PreviewSystem.Validity CheckPlacementValidity(Vector3Int gridPosition, int selectedObjectIndex, bool v)
    //{
    //    if (playerVariables.resources < database.objectsData[selectedObjectIndex].Cost)
    //        return PreviewSystem.Validity.NOFUNDS;

    //    GridData selectedData = gridData;
    //    return selectedData.CanPlaceObjectAt(gridPosition, database.objectsData[selectedObjectIndex].Size) ? PreviewSystem.Validity.OPEN : PreviewSystem.Validity.TAKEN;
    //}

    public void StopPlacement()
    {
        if (buildingState == null)
            return;
        outlineSelection.SetActive(true);
        gridVisualization.SetActive(false);
        buildingState.EndState();
        inputManager.OnClicked -= PlaceStructure;
        inputManager.OnExit -= StopPlacement;
        lastDetectedPosition = Vector3Int.zero;
        buildingState = null;
    }

    private void Update()
    {
        if (buildingState == null)
            return;
        Vector3 mousePosition = inputManager.GetSelectedMapPosition();
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);
        if (lastDetectedPosition != gridPosition)
        {
            buildingState.UpdateState(gridPosition, playerVariables);
            lastDetectedPosition = gridPosition;
        }
        if (towerBuyingPanel.active == false)
        {
            StopPlacement();
        }
    }
}
