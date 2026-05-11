using System.Collections.Generic;
using UnityEngine;

public enum FSMState { Idle, MoveToTarget, PerformAction, Planning, Replan }

public class GOAP_Agent : MonoBehaviour
{
    public MovementController movement;

    private IFSM_State currentState;
    public FSMState currentFSMState;
    private Dictionary<FSMState, IFSM_State> states = new Dictionary<FSMState, IFSM_State>();

    private Queue<GOAP_Action> currentPlan = new Queue<GOAP_Action>();
    private bool inRange = false;
    private bool performingAction = false;

    public Dictionary<string, bool> worldState = new Dictionary<string, bool>();
    private Dictionary<string, bool> goalState = new Dictionary<string, bool>();

    public List<GOAP_Action> availableActions = new List<GOAP_Action>();

    void Awake()
    {
        movement = GetComponent<MovementController>();

        states[FSMState.Idle] = new Idle_State(this);
        states[FSMState.MoveToTarget] = new MoveToTarget_State(this);
        states[FSMState.PerformAction] = new PerformAction_State(this);
        states[FSMState.Planning] = new Planning_State(this);
        states[FSMState.Replan] = new Replanning_State(this);

        GOAP_Action[] actions = GetComponents<GOAP_Action>();
        availableActions = new List<GOAP_Action>(actions);

        ChangeState(FSMState.Idle);
    }

    void Update() => currentState?.OnUpdate();

    public void ChangeState(FSMState newState)
    {
        if (!states.ContainsKey(newState)) return;

        currentState?.OnExit();
        currentState = states[newState];

        currentFSMState = newState;

        currentState.OnEnter();
        Debug.Log("GOAP_Agent: Cambiando a estado -> " + newState);
    }

    // ===================== PLANIFICACION =====================
    public void BuildPlan()
    {
        if (goalState.Count == 0)
        {
            Debug.LogWarning("GOAP_Agent: No hay goal definido.");
            return;
        }

        GOAP_Planner planner = new GOAP_Planner();
        Queue<GOAP_Action> newPlan = planner.BuildPlan(this, goalState);

        if (newPlan == null || newPlan.Count == 0)
        {
            currentPlan.Clear();
            Debug.LogWarning("GOAP_Agent: Plan vacío, no se puede continuar.");
            return;
        }

        List<GOAP_Action> tempList = new List<GOAP_Action>(newPlan);
        tempList.Reverse();
        currentPlan = new Queue<GOAP_Action>(tempList);

        Debug.Log("GOAP_Agent: Plan generado con " + currentPlan.Count + " acciones");
        DebugCurrentPlan();
    }

    public bool HasPlan() => currentPlan.Count > 0;
    public GOAP_Action GetCurrentAction() => currentPlan.Count > 0 ? currentPlan.Peek() : null;

    public void ConsumeCurrentAction()
    {
        if (currentPlan.Count == 0) return;
        GOAP_Action a = currentPlan.Dequeue();
        a.ResetAction();
        inRange = false;
        performingAction = false;
    }

    public void ClearPlan()
    {
        foreach (var a in currentPlan) a.ResetAction();
        currentPlan.Clear();
        inRange = false;
        performingAction = false;
    }

    // ===================== WORLD STATE =====================
    public bool GetWorldState(string key) => worldState.TryGetValue(key, out bool value) && value;
    public void SetWorldState(string key, bool value) => worldState[key] = value;
    public Dictionary<string, bool> GetWorldStateDict() => new Dictionary<string, bool>(worldState);

    // ===================== GOALS =====================
    public void SetGoalState(Dictionary<string, bool> goal)
    {
        goalState = new Dictionary<string, bool>(goal);
        Debug.Log("GOAP_Agent: Goal asignado (sin replan automatico)");
    }

    public Dictionary<string, bool> GetGoalState() => new Dictionary<string, bool>(goalState);

    public void ClearGoalState()
    {
        goalState.Clear();
        Debug.Log("GOAP_Agent: Goals limpiados (sin replan automatico)");
    }

    // ===================== FLAGS =====================
    public void SetInRange(bool value) => inRange = value;
    public bool IsInRange() => inRange;
    public void SetPerformingAction(bool value) => performingAction = value;
    public bool IsPerformingAction() => performingAction;

    // ===================== DEBUG =====================
    public void DebugCurrentPlan()
    {
        if (currentPlan.Count == 0)
        {
            Debug.Log("GOAP_Agent: Plan vacío");
            return;
        }

        string planStr = "GOAP_Agent: Plan actual -> ";
        foreach (var action in currentPlan)
            planStr += action.actionName + " -> ";
        planStr = planStr.TrimEnd(' ', '-', '>');
        Debug.Log(planStr);
    }

    // ===================== REPLAN =====================
    public void Replan()
    {
        ClearPlan();
        movement?.Motor.Stop();

        if (goalState.Count > 0)
        {
            BuildPlan();

            if (HasPlan())
                ChangeState(FSMState.Planning);
            else
                ChangeState(FSMState.Idle);
        }
        else
        {
            ChangeState(FSMState.Idle);
        }
    }

    public void AbortCurrentPlan()
    {
        ClearPlan();
        movement?.Motor.Stop();
        ChangeState(FSMState.Idle);
    }

    public FSMState GetCurrentFSMState()
    {
        if (currentState == null) return FSMState.Idle;
        return currentFSMState;
    }
}