using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlacementState : IBuildingState
{
    private int selectedObjectIndex = -1;
    int ID;
    Grid grid;
    PreviewSystem previewSystem;
    ObjectsDatabaseSO database;
    GridData gridData;
    ObjectPlacer objectPlacer;

    public PlacementState(int iD,
                          Grid grid,
                          PreviewSystem previewSystem,
                          ObjectsDatabaseSO database,
                          GridData gridData,
                          ObjectPlacer objectPlacer)
    {
        ID = iD;
        this.grid = grid;
        this.previewSystem = previewSystem;
        this.database = database;
        this.gridData = gridData;
        this.objectPlacer = objectPlacer;

        selectedObjectIndex = database.objectsData.FindIndex(data => data.ID == ID);
        if (selectedObjectIndex > -1)
        {
            //gridVisualization.SetActive(true);
            previewSystem.StartShowingPlacementPreview(database.objectsData[selectedObjectIndex].Prefab,
                database.objectsData[selectedObjectIndex].Size);
        }
        else
        {
            throw new System.Exception($"No object with ID {ID}");
        }

    }

    public void EndState()
    {
        previewSystem.StopShowingPreview();
    }

    public void OnAction(Vector3Int gridPosition, PlayerVariables playerVariables, GameObject goldCounter)
    {
        PreviewSystem.Validity placementValidity = CheckPlacementValidity(gridPosition, selectedObjectIndex, playerVariables);
        if (placementValidity != PreviewSystem.Validity.OPEN)
            return;

        int index = objectPlacer.PlaceObject(database.objectsData[selectedObjectIndex].Prefab, grid.CellToWorld(gridPosition));

        gridData.AddObjectAt(gridPosition,
            database.objectsData[selectedObjectIndex].Size,
            database.objectsData[selectedObjectIndex].ID,
            index);

        //Update resources
        playerVariables.resources -= database.objectsData[selectedObjectIndex].Cost;
        goldCounter.GetComponentInChildren<GoldCounter>().UpdateDisplay();

        previewSystem.UpdatePosition(grid.CellToWorld(gridPosition), CheckPlacementValidity(gridPosition, selectedObjectIndex, playerVariables));

    }

    private PreviewSystem.Validity CheckPlacementValidity(Vector3Int gridPosition, int selectedObjectIndex, PlayerVariables playerVariables)
    {
        if (playerVariables.resources < database.objectsData[selectedObjectIndex].Cost)
            return PreviewSystem.Validity.NOFUNDS;

        GridData selectedData = gridData;
        return selectedData.CanPlaceObjectAt(gridPosition, database.objectsData[selectedObjectIndex].Size) ? PreviewSystem.Validity.OPEN : PreviewSystem.Validity.TAKEN;
    }

    public void UpdateState(Vector3Int gridPosition, PlayerVariables playerVariables)
    {
        PreviewSystem.Validity placementValidity = CheckPlacementValidity(gridPosition, selectedObjectIndex, playerVariables);

        previewSystem.UpdatePosition(grid.CellToWorld(gridPosition), placementValidity);
    }
}
