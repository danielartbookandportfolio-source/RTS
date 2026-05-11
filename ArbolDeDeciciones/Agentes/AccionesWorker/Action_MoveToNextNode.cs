using UnityEngine;

public class Action_MoveToNextNode : GOAP_Action
{
    int currentNode;

    // FLAG SENCILLA
    private bool validNode = false;

    void Awake()
    {
        actionName = "MoveToNetNode";
        effects.Add("NextNodeActive", true);
    }

    public override bool RequiresInRange() => true;
    public override bool CanPerformNow(GOAP_Agent agent) => true;

    public override bool Prepare(GOAP_Agent agent)
    {
        Unit unitRef = agent.GetComponent<Unit>();

        currentNode = unitRef.currentNode;

        // FLAG: validar indice antes de usarlo
        validNode =
            unitRef.PathNodeTarget != null &&
            currentNode >= 0 &&
            currentNode < unitRef.PathNodeTarget.Count;

        if (!validNode)
            return false;

        Vector3 NextNode = unitRef.PathNodeTarget[currentNode];
        SetTarget(NextNode, MethodMov.PathMov);

        return true;
    }

    public override bool Perform(GOAP_Agent agent)
    {
        if (!validNode)
            return false;

        Unit unitRef = agent.GetComponent<Unit>();

        if (currentNode == unitRef.currentNode)
        {
            unitRef.currentNode++;
        }

        return true;
    }

    public override bool IsDone(GOAP_Agent agent)
    {
        return validNode;
    }

    public override void ResetAction()
    {
        validNode = false;
    }

    public override float GetCost() => 1f;
}
