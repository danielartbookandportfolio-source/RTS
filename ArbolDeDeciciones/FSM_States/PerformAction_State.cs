using UnityEngine;

public class PerformAction_State : IFSM_State
{
    private GOAP_Agent agent;
    private GOAP_Action currentAction;
    private bool actionPrepared;

    public PerformAction_State(GOAP_Agent agent)
    {
        this.agent = agent;
    }

    public void OnEnter()
    {
        actionPrepared = false;
        currentAction = agent.GetCurrentAction();
    }

    public void OnUpdate()
    {
        if (!agent.HasPlan())
        {
            agent.ChangeState(FSMState.Idle);
            return;
        }

        if (currentAction == null)
        {
            agent.ChangeState(FSMState.Replan);
            return;
        }

        // Preparar accion (una sola vez)
        if (!actionPrepared)
        {
            bool prepared = currentAction.Prepare(agent);

            if (!prepared)
            {
                // La accion aun no puede ejecutarse, esperar
                return;
            }

            actionPrepared = true;
            Debug.Log("PerformAction: accion preparada -> " + currentAction.actionName);
        }

        // Si requiere rango, delegar movimiento
        if (currentAction.RequiresInRange() && !agent.IsInRange())
        {
            agent.ChangeState(FSMState.MoveToTarget);
            return;
        }

        // Ejecutar accion
        bool finished = currentAction.Perform(agent);

        if (!finished)
            return;

        Debug.Log("PerformAction: accion completada -> " + currentAction.actionName);

        agent.ConsumeCurrentAction();
        actionPrepared = false;
        currentAction = agent.GetCurrentAction();

        if (currentAction == null)
            agent.ChangeState(FSMState.Idle);
    }

    public void OnExit()
    {
        agent.SetPerformingAction(false);
        agent.SetInRange(false);
        agent.movement?.Motor.Stop();
    }
}
