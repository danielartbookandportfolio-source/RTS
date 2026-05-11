using UnityEngine;

public class Action_GatherStructureToBuild : GOAP_Action
{
    private float actionDuration = 2f;
    private float actionStartTime = -1f;
    private bool actionDone = false;

    void Awake()
    {
        actionName = "GatherStructureToBuild";

        preconditions.Add("StructureFound", true);
        effects.Add("StructureIsBuilt", true);

        preconditionsPriority.Add("Structures", true);
    }

    public override bool RequiresInRange() => true;

    public override bool CanPerformNow(GOAP_Agent agent)
    {
        Worker worker = agent.GetComponent<Worker>();

        // Validar que targetPos tenga un valor distinto de Vector3.zero
        if (worker.targetPos == Vector3.zero)
        {
            Debug.LogError("GatherStructureToBuid: targetPos vacio");

            return false;
        }

        return true;
    }

    public override bool Prepare(GOAP_Agent agent)
    {
        Debug.Log("Incio Accion Gather StructureToBuild");

        Worker worker = agent.GetComponent<Worker>();
        if (worker == null || worker.targetPos == Vector3.zero)
        {
            Debug.LogError("No existe un target");

            return false;
        }

        SetTarget(worker.targetPos, MethodMov.PathMov);
        Debug.Log("GatherStructure: target asignado");

        return true;
    }

    public override bool Perform(GOAP_Agent agent)
    {
        Worker worker = agent.GetComponent<Worker>();
        if (worker == null || worker.structureTarget == null)
            return true;

        StructureProperties structure = worker.structureTarget.GetComponent<StructureProperties>();

        if (actionStartTime < 0f)
        {
            actionStartTime = Time.time;
            Debug.Log("BuildStructure: iniciando construccion");
        }

        // Esperar tiempo de acción
        if (Time.time - actionStartTime < actionDuration)
            return false;

        // Añadir progreso de construcción
        structure.AddConstructionProgress(5);

        // Reiniciar timer para seguir construyendo
        actionStartTime = Time.time;

        // Revisar si terminó
        if (structure.IsConstructionComplete())
        {
            actionDone = true;

            worker.targetPos = Vector3.zero;

            Debug.Log("BuildStructure: estructura completada");
            return true;
        }

        return false;
    }

    public override bool IsDone(GOAP_Agent agent) => actionDone;

    public override void ResetAction()
    {
        actionDone = false;
        actionStartTime = -1f;
    }

    public override float GetCost() => actionDuration;
}
