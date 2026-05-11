using UnityEngine;

public class Action_PrepareMove : GOAP_Action
{
    void Awake()
    {
        actionName = "PrepareMove";
        preconditions.Clear();
        effects.Add("MovePrepared", true);
    }

    public override bool RequiresInRange() => false;
    public override bool CanPerformNow(GOAP_Agent agent) => true;

    public override bool Prepare(GOAP_Agent agent)
    {
        Debug.Log("Action_PrepareMove: Prepare");
        return true;
    }

    public override bool Perform(GOAP_Agent agent) => true;
    public override bool IsDone(GOAP_Agent agent) => true;
    public override void ResetAction() { }
    public override float GetCost() => 1f;
}