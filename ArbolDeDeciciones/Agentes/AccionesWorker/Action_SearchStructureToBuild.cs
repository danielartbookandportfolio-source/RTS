using UnityEngine;

public class Action_SearchStrucutreToBuild : GOAP_Action
{
    private bool done = false;
    private Transform targetRef;

    void Awake()
    {
        actionName = "SearchStructureToBuild";

        effects.Add("StructureFound", true);
    }

    // ---------------- NO REQUIERE RANGO ----------------
    public override bool RequiresInRange() => false;

    // ---------------- VALIDACION ----------------
    public override bool CanPerformNow(GOAP_Agent agent)
    {
        Worker workerRef = agent.GetComponent<Worker>();

        // FIX: acción inválida si no hay target
        if (workerRef == null || workerRef.structureTarget == null)
        {
            return false;
        }

        return true;
    }

    // ---------------- PREPARACION ----------------
    public override bool Prepare(GOAP_Agent agent)
    {
        Worker workerRef = agent.GetComponent<Worker>();

        // FIX CRITICO: si no hay target, salir del GOAP completamente
        if (workerRef == null || workerRef.structureTarget == null)
        {
            Debug.Log("SearchStructureToBuild: target null, cancelando GOAP");

            agent.ClearPlan();
            agent.ClearGoalState();
            agent.ChangeState(FSMState.Idle);

            return false;
        }

        ResourceReservation resourceReserve = workerRef.structureTarget.GetComponent<ResourceReservation>();

        if (resourceReserve != null)
        {
            resourceReserve.TryReserve(gameObject);
        }
        
        workerRef.targetPos = workerRef.structureTarget.transform.position;

        return true;
    }

    // ---------------- EJECUCION ----------------
    public override bool Perform(GOAP_Agent agent)
    {
        Worker workerRef = agent.GetComponent<Worker>();

        // FIX DEFENSIVO: si desaparece el target durante ejecución
        if (workerRef == null || workerRef.structureTarget == null)
        {
            Debug.Log("SearchStructureToBuild: abortado en runtime");

            done = false;
            return true; // salir de la acción
        }

        done = true;

        Debug.Log("SearchStructureToBuild: completado");

        return true;
    }

    // ---------------- COMPLETADO ----------------
    public override bool IsDone(GOAP_Agent agent)
    {
        return done;
    }

    // ---------------- RESET ----------------
    public override void ResetAction()
    {
        done = false;
    }

    // ---------------- COSTO ----------------
    public override float GetCost()
    {
        return 1f;
    }
}