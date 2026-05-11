using UnityEngine;

public class Planning_State : IFSM_State
{
    private GOAP_Agent agent;

    public Planning_State(GOAP_Agent agent)
    {
        this.agent = agent;
    }

    public void OnEnter()
    {
        Debug.Log("Planning_State: Construyendo plan...");
        agent.BuildPlan();

        if (agent.HasPlan())
            agent.ChangeState(FSMState.PerformAction);
        else
            agent.ChangeState(FSMState.Idle);
    }

    public void OnUpdate()
    {
        // Mientras se planea no hacemos nada
    }

    public void OnExit() { }
}
