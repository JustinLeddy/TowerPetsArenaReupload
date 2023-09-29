using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlacementSystem : MonoBehaviour
{
    public GameObject towerBuyingPanel;
    [SerializeField]
    GameObject mouseIndicator;
    [SerializeField]
    private InputManager inputManager;
    [SerializeField]
    private Grid grid;

    [SerializeField]
    private ObjectsDatabaseSO database;
    private int selectedObjectIndex = -1;

    [SerializeField]
    private GameObject gridVisualization;

    private GridData gridData;

    private List<GameObject> placedGameObjects = new List<GameObject>();

    [SerializeField]
    private PreviewSystem preview;

    private Vector3Int lastDetectedPosition = Vector3Int.zero;

    [SerializeField]
    private PlayerVariables playerVariables;
    [SerializeField]
    private GameObject goldCounter;

    private void Start()
    {
        StopPlacement();
        gridData = new GridData();
    }

    public void StartPlacement(int ID)
    {
        StopPlacement();
        selectedObjectIndex = database.objectsData.FindIndex(data => data.ID == ID);
        if (selectedObjectIndex < 0)
        {
            Debug.LogError($"No ID Found {ID}");
            return;
        }
        gridVisualization.SetActive(true);
        preview.StartShowingPlacementPreview(database.objectsData[selectedObjectIndex].Prefab,
            database.objectsData[selectedObjectIndex].Size);
        inputManager.OnClicked += PlaceStructure;
        inputManager.OnExit += StopPlacement;
    }

    private void PlaceStructure()
    {
        if (inputManager.IsPointerOverUI())
            return;
        Vector3 mousePosition = inputManager.GetSelectedMapPosition();
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);
        //print("Grid pos: " + gridPosition);
        PreviewSystem.Validity placementValidity = CheckPlacementValidity(gridPosition, selectedObjectIndex, false);
        if (placementValidity != PreviewSystem.Validity.OPEN)
            return;

        GameObject newObject = Instantiate(database.objectsData[selectedObjectIndex].Prefab);
        newObject.transform.position = grid.CellToWorld(gridPosition);
        placedGameObjects.Add(newObject);
        gridData.AddObjectAt(gridPosition,
            database.objectsData[selectedObjectIndex].Size,
            database.objectsData[selectedObjectIndex].ID,
            placedGameObjects.Count - 1);
        
        //Update resources
        playerVariables.resources -= database.objectsData[selectedObjectIndex].Cost;
        goldCounter.GetComponentInChildren<GoldCounter>().UpdateDisplay();

        preview.UpdatePosition(grid.CellToWorld(gridPosition), CheckPlacementValidity(gridPosition, selectedObjectIndex, false));
    }

    private PreviewSystem.Validity CheckPlacementValidity(Vector3Int gridPosition, int selectedObjectIndex, bool v)
    {
        if (playerVariables.resources < database.objectsData[selectedObjectIndex].Cost)
            return PreviewSystem.Validity.NOFUNDS;

        GridData selectedData = gridData;
        return selectedData.CanPlaceObjectAt(gridPosition, database.objectsData[selectedObjectIndex].Size) ? PreviewSystem.Validity.OPEN : PreviewSystem.Validity.TAKEN;
    }

    public void StopPlacement()
    {
        selectedObjectIndex = -1;
        gridVisualization.SetActive(false);
        preview.StopShowingPreview();
        inputManager.OnClicked -= PlaceStructure;
        inputManager.OnExit -= StopPlacement;
        lastDetectedPosition = Vector3Int.zero;
    }

    private void Update()
    {
        if (selectedObjectIndex < -1)
            return;
        Vector3 mousePosition = inputManager.GetSelectedMapPosition();
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);
        if (lastDetectedPosition != gridPosition && selectedObjectIndex != -1)
        {
            PreviewSystem.Validity placementValidity = CheckPlacementValidity(gridPosition, selectedObjectIndex, false);

            mouseIndicator.transform.position = mousePosition;
            preview.UpdatePosition(grid.CellToWorld(gridPosition), placementValidity);
            lastDetectedPosition = gridPosition;
        }
        if (towerBuyingPanel.active == false)
        {
            StopPlacement();
        }
    }
}
