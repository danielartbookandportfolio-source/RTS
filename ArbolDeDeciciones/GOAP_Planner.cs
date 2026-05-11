using System.Collections.Generic;

public class GOAP_Planner
{
    // Construye plan usando backtracking orientado al goal
    public Queue<GOAP_Action> BuildPlan(GOAP_Agent agent, Dictionary<string, bool> goal)
    {
        List<GOAP_Action> usableActions = agent.availableActions;
        Dictionary<string, bool> worldState = new Dictionary<string, bool>(agent.worldState);

        List<GOAP_Action> plan = new List<GOAP_Action>();

        if (PlanRecursive(worldState, goal, usableActions, plan))
        {
            // Invertimos plan porque se construyó desde goal hacia el inicio
            plan.Reverse();
            Queue<GOAP_Action> finalPlan = new Queue<GOAP_Action>();
            foreach (var a in plan)
                finalPlan.Enqueue(a);
            return finalPlan;
        }

        // Si no hay plan válido
        return null;
    }

    private bool PlanRecursive(
        Dictionary<string, bool> currentState,
        Dictionary<string, bool> goal,
        List<GOAP_Action> availableActions,
        List<GOAP_Action> plan)
    {
        // Si el goal ya está cubierto por el estado actual
        bool goalMet = true;
        foreach (var g in goal)
        {
            if (!currentState.ContainsKey(g.Key) || currentState[g.Key] != g.Value)
            {
                goalMet = false;
                break;
            }
        }
        if (goalMet)
            return true;

        // Buscar acciones relevantes que puedan contribuir al goal
        foreach (GOAP_Action action in availableActions)
        {
            if (ActionCanContributeToGoal(action, goal))
            {
                // Copia del estado para prueba
                Dictionary<string, bool> stateAfterAction = new Dictionary<string, bool>(currentState);

                // Aplicar efectos de la acción
                foreach (var e in action.effects)
                    stateAfterAction[e.Key] = e.Value;

                // Recursivamente intentar cubrir precondiciones de esta acción
                if (PlanRecursive(stateAfterAction, action.preconditions, availableActions, plan))
                {
                    // Si fue exitoso, agregar acción al plan
                    plan.Add(action);
                    return true;
                }
            }
        }

        // Ninguna acción pudo contribuir
        return false;
    }

    private bool ActionCanContributeToGoal(GOAP_Action action, Dictionary<string, bool> goal)
    {
        foreach (var e in action.effects)
        {
            if (goal.ContainsKey(e.Key) && goal[e.Key] == e.Value)
                return true;
        }
        return false;
    }
}
