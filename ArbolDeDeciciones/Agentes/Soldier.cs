using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(GOAP_Agent))]
public class Soldier : Unit
{
    public ResourceContract resourceContract = null;

    void Start()
    {
        goapAgent = GetComponent<GOAP_Agent>();

        goapAgent.Replan();
    }
    // ---------------- RESET STATE ----------------
    public void ClearGoalListState()
    {
        goapAgent.ClearPlan();       // limpia plan pendiente
        goapAgent.ClearGoalState();  // limpia goals activos

        // Reset worldState relevante
        goapAgent.worldState["MovePrepared"] = false;
        goapAgent.worldState["InFormationPos"] = false;

        targetPos = Vector3.zero;

        if (resourceContract != null)
        {
            resourceContract.Release();
            resourceContract = null;
        }
    }

    // ---------------- MOVE MODE ----------------
    public void SetMouseFormationAction(Vector3 mouseDestinePos)
    {
        ClearGoalListState(); // primero limpiar todo

        targetPos = mouseDestinePos;

        goapAgent.SetGoalState(
            new Dictionary<string, bool> { { "InFormationPos", true } }
        );

        goapAgent.Replan(); // Genera plan automáticamente para mover
        Debug.Log("Worker: move to position -> " + targetPos);
    }
}
