using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemovingState : IBuildingState
{
    private int gameObjectIndex = -1;
    Grid grid;
    PreviewSystem previewSystem;
    GridData gridData;
    ObjectPlacer objectPlacer;

    public RemovingState(Grid grid,
                         PreviewSystem previewSystem,
                         GridData gridData,
                         ObjectPlacer objectPlacer)
    {
        this.grid = grid;
        this.previewSystem = previewSystem;
        this.gridData = gridData;
        this.objectPlacer = objectPlacer;


    }

    public void EndState()
    {
        
    }

    public void OnAction(Vector3Int gridPosition, PlayerVariables playerVariables, GameObject goldCounter)
    {
        gameObjectIndex = gridData.GetRepresentationIndex(gridPosition);
        if (gameObjectIndex == -1)
            return;

        gridData.RemoveObjectAt(gridPosition);
        objectPlacer.RemoveObjectAt(gameObjectIndex);
    }

    public void UpdateState(Vector3Int gridPosition, PlayerVariables playerVariables)
    {
        
    }
}
