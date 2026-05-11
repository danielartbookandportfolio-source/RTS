using UnityEngine;

public class Action_MoveToFormation : GOAP_Action
{
    // FLAGS SENCILLAS
    private bool targetPrepared = false;
    private bool reachedTarget = false;

    void Awake()
    {
        actionName = "MoveToFormation";
        preconditions.Add("MovePrepared", true);
        effects.Add("InFormationPos", true);
    }

    public override bool RequiresInRange() => true;
    public override bool CanPerformNow(GOAP_Agent agent) => true;

    public override bool Prepare(GOAP_Agent agent)
    {
        Unit unitRef = agent.GetComponent<Unit>();
        if (unitRef == null)
            return false;

        targetPrepared = true;
        reachedTarget = false;

        SetTarget(unitRef.targetPos, unitRef.methodMov);
        return true;
    }

    public override bool Perform(GOAP_Agent agent)
    {
        // no se cambia el flujo
        return false;
    }

    public override bool IsDone(GOAP_Agent agent)
    {
        if (!targetPrepared)
            return false;

        Unit unitRef = agent.GetComponent<Unit>();

        if (Vector3.Distance(agent.transform.position, unitRef.targetPos) <= 0.5f)
        {
            reachedTarget = true;
        }

        return reachedTarget;
    }

    public override void ResetAction()
    {
        targetPrepared = false;
        reachedTarget = false;
    }

    public override float GetCost() => 1f;
}
