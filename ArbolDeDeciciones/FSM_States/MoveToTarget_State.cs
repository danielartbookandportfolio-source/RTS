using UnityEngine;
using System.Collections.Generic;

public class MoveToTarget_State : IFSM_State
{
    private GOAP_Agent agent;
    private GOAP_Action currentAction;

    public MoveToTarget_State(GOAP_Agent agent)
    {
        this.agent = agent;
    }

    public void OnEnter()
    {
        Debug.Log("MoveToTarget_State: Enter");

        currentAction = agent.GetCurrentAction();
        if (currentAction == null || !currentAction.HasTarget())
        {
            Debug.LogError("MoveToTarget: accion sin target");
            agent.ChangeState(FSMState.Replan);
            return;
        }

        var levelGen = LevelGeneration.Instance;

        Hex startHex = levelGen.GetClosestHex(agent.transform.position);
        Hex goalHex = levelGen.GetClosestHex(currentAction.GetTargetPosition());

        if (startHex == null || goalHex == null)
        {
            Debug.LogError("MoveToTarget: startHex o goalHex null");
            agent.ChangeState(FSMState.Replan);
            return;
        }

        IEnumerable<Hex> allHexes = levelGen.dicHex.Values;

        agent.SetInRange(false);

        agent.movement.MoveTo(
            currentAction.GetTargetPosition(),
            startHex,
            goalHex,
            currentAction.GetPathMethod()
        );

        Debug.Log("MoveToTarget: moving");
    }

    public void OnUpdate()
    {
        if (agent.movement.Motor.IsArrived)
        {
            agent.SetInRange(true);
            agent.ChangeState(FSMState.PerformAction);
        }
    }

    public void OnExit()
    {
        // NO detener movimiento aqui
    }
}
