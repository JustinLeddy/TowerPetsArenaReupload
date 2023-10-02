using UnityEngine;

public interface IBuildingState
{
    void EndState();
    void OnAction(Vector3Int gridPosition, PlayerVariables playerVariables, GameObject goldCounter);
    void UpdateState(Vector3Int gridPosition, PlayerVariables playerVariables);
}