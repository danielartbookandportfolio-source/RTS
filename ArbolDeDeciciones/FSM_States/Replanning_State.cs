using UnityEngine;

public class Replanning_State : IFSM_State
{
    private GOAP_Agent agent;

    public Replanning_State(GOAP_Agent agent)
    {
        this.agent = agent;
    }

    public void OnEnter()
    {
        // Solo reconstruye el plan si es necesario, sin borrar el plan actual
        agent.BuildPlan();
        Debug.Log("Replanning_State: Se construyó/revalidó el plan sin borrar el anterior.");
    }

    public void OnUpdate()
    {
        // Después de replanificar, volvemos al estado de acción o idle
        if (agent.HasPlan())
            agent.ChangeState(FSMState.PerformAction);
        else
            agent.ChangeState(FSMState.Idle);
    }

    public void OnExit() { }
}
