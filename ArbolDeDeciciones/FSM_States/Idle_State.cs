using UnityEngine;

public class Idle_State : IFSM_State
{
    private GOAP_Agent agent;

    public Idle_State(GOAP_Agent agent)
    {
        this.agent = agent;
    }

    public void OnEnter() { }

    public void OnUpdate()
    {
        if (!agent.HasPlan())
        {
            agent.BuildPlan();  // construye plan basado en los goals activos
            if (agent.HasPlan())
            {
                agent.DebugCurrentPlan();
                agent.ChangeState(FSMState.PerformAction);
            }
        }
        else
        {
            agent.DebugCurrentPlan();
            agent.ChangeState(FSMState.PerformAction);
        }
    }

    public void OnExit() { }
}
