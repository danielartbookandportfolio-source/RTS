using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(GOAP_Agent))]
public class Worker : Unit
{
    public ResourceType resourceType = ResourceType.None;
    public GameObject structureTarget = null;
    private ResourceContract resourceContract = null;

    void Start()
    {
        goapAgent = GetComponent<GOAP_Agent>();
    }

    // ---------------- FORCE STOP GOAP ----------------
    void ForceStopAgent()
    {
        if (goapAgent == null)
            return;

        // detener movimiento
        goapAgent.movement?.Motor.Stop();

        // reset flags internos reales
        goapAgent.SetPerformingAction(false);
        goapAgent.SetInRange(false);

        // forzar estado Idle
        goapAgent.ChangeState(FSMState.Idle);
    }

    // ---------------- RESET STATE ----------------
    public void ClearGoalListState()
    {
        goapAgent.ClearPlan();
        goapAgent.ClearGoalState();

        // world state base
        goapAgent.worldState["resourceFound"] = false;
        goapAgent.worldState["hasResource"] = false;
        goapAgent.worldState["depositResource"] = false;

        goapAgent.worldState["MovePrepared"] = false;
        goapAgent.worldState["InFormationPos"] = false;

        goapAgent.worldState["StructureFound"] = false;
        goapAgent.worldState["StructureIsBuilt"] = false;

        // reset contexto
        resourceType = ResourceType.None;
        structureTarget = null;
        targetPos = Vector3.zero;

        // liberar contrato
        if (resourceContract != null)
        {
            resourceContract.Release();
            resourceContract = null;
        }
    }

    // ---------------- PREP STATES ----------------
    void PrepareWorldStateForResource()
    {
        goapAgent.worldState["resourceFound"] = false;
        goapAgent.worldState["hasResource"] = false;
        goapAgent.worldState["depositResource"] = false;

        goapAgent.worldState["StructureFound"] = false;
        goapAgent.worldState["StructureIsBuilt"] = false;
    }

    void PrepareWorldStateForBuild()
    {
        goapAgent.worldState["StructureFound"] = false;
        goapAgent.worldState["StructureIsBuilt"] = false;

        goapAgent.worldState["resourceFound"] = false;
        goapAgent.worldState["hasResource"] = false;
    }

    void PrepareWorldStateForMove()
    {
        goapAgent.worldState["MovePrepared"] = false;
        goapAgent.worldState["InFormationPos"] = false;
    }

    // ---------------- RESOURCE MODE ----------------
    public void CollectResource(ResourceType resourceTarget)
    {
        releaseContract();
        ForceStopAgent();
        ClearGoalListState();

        resourceType = resourceTarget;

        PrepareWorldStateForResource();

        goapAgent.SetGoalState(
            new Dictionary<string, bool> { { "depositResource", true } }
        );

        goapAgent.Replan();
    }

    // ---------------- FORMATION MODE ----------------
    public void SetMouseFormationAction(Vector3 mouseDestinePos)
    {
        releaseContract();
        ForceStopAgent();
        ClearGoalListState();

        targetPos = mouseDestinePos;
        methodMov = MethodMov.PathDirectMov;

        PrepareWorldStateForMove();

        goapAgent.SetGoalState(
            new Dictionary<string, bool> { { "InFormationPos", true } }
        );

        goapAgent.Replan();
    }

    // ---------------- ACTION MODE ----------------
    public void SetMoveToAction(Vector3 mouseDestinePos)
    {
        releaseContract();
        ForceStopAgent();
        ClearGoalListState();

        targetPos = mouseDestinePos;
        methodMov = MethodMov.PathMov;

        PrepareWorldStateForMove();

        goapAgent.SetGoalState(
            new Dictionary<string, bool> { { "InFormationPos", true } }
        );

        goapAgent.Replan();
    }

    // ---------------- BUILD MODE ----------------
    public void SetBuiltStructure(GameObject structureToBuild)
    {
        releaseContract();
        ForceStopAgent();
        ClearGoalListState();

        structureTarget = structureToBuild;

        PrepareWorldStateForBuild();

        goapAgent.SetGoalState(
            new Dictionary<string, bool> { { "StructureIsBuilt", true } }
        );

        goapAgent.Replan();
    }

    // ---------------- CONTRACT ----------------
    public void SetResourceContract(ResourceContract contractRef)
    {
        resourceContract = contractRef;
    }

    public ResourceContract GetResourceContract()
    {
        if (resourceContract == null)
            return null;

        if (!resourceContract.IsValid())
        {
            resourceContract.Release();
            resourceContract = null;
            return null;
        }

        return resourceContract;
    }

    public void releaseContract()
    {
        if (resourceContract != null)
        {
            resourceContract.Release();
        }

        resourceContract = null;
    }
}