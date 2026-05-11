using UnityEngine;

public class Action_GatherResource : GOAP_Action
{
    private float actionDuration = 2f;
    private float actionStartTime = -1f;
    private bool actionDone = false;

    void Awake()
    {
        actionName = "GatherResource";

        preconditions.Add("resourceFound", true);
        effects.Add("hasResource", true);

        preconditionsPriority.Add("Resources", true);
    }

    public override bool RequiresInRange() => true;

    public override bool CanPerformNow(GOAP_Agent agent)
    {
        Worker worker = agent.GetComponent<Worker>();

        if (worker == null)
            return false;

        if (worker.targetPos == Vector3.zero)
        {
            Debug.LogWarning("GatherResource: targetPos vacio");
            return false;
        }

        return true;
    }

    public override bool Prepare(GOAP_Agent agent)
    {
        Debug.Log("Inicio accion GatherResource");

        Worker worker = agent.GetComponent<Worker>();

        if (worker == null)
        {
            Debug.LogError("Worker no encontrado");
            return false;
        }

        SetTarget(worker.targetPos, MethodMov.PathMov);

        Debug.Log("GatherResource: target enviado al sistema de movimiento -> " + worker.targetPos);

        return true;
    }

    public override bool Perform(GOAP_Agent agent)
    {
        if (actionStartTime < 0f)
        {
            actionStartTime = Time.time;
            Debug.Log("GatherResource: iniciando recoleccion");
        }

        if (Time.time - actionStartTime < actionDuration)
            return false;

        actionDone = true;

        Worker worker = agent.GetComponent<Worker>();
        if (worker != null)
            worker.targetPos = Vector3.zero;

        Debug.Log("GatherResource: recoleccion completada");

        return true;
    }

    public override bool IsDone(GOAP_Agent agent)
    {
        return actionDone;
    }

    public override void ResetAction()
    {
        actionDone = false;
        actionStartTime = -1f;
    }

    public override float GetCost()
    {
        return actionDuration;
    }
}