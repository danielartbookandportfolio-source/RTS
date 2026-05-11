using UnityEngine;

public class Action_DepositResource : GOAP_Action
{
    private float unloadDuration = 1f;
    private float actionStartTime = -1f;
    private bool actionDone = false;

    void Awake()
    {
        actionName = "DepositResource";

        // Precondición: el agente debe tener recurso
        preconditions.Add("hasResource", true);

        // Efecto: recurso depositado
        effects.Add("depositResource", true);

        preconditionsPriority.Add("Resources", true);
    }

    public override bool RequiresInRange() => true;

    public override bool CanPerformNow(GOAP_Agent agent)
    {
        Worker worker = agent.GetComponent<Worker>();

        if (worker.targetPos != Vector3.zero)
        {
            Debug.LogError("DepositResource: targetPos vacio");
            return false;
        }

        return true;
    }

    public override bool Prepare(GOAP_Agent agent)
    {
        Worker worker = agent.GetComponent<Worker>();

        // Buscar el almacén más cercano
        GameObject[] almacenes = GameObject.FindGameObjectsWithTag("CastleSpawnTag");
        if (almacenes == null || almacenes.Length == 0) return false;

        Vector3 agentPos = agent.transform.position;
        GameObject closest = null;
        float minDist = float.MaxValue;

        foreach (GameObject a in almacenes)
        {
            if (a == null) continue;

            float d = Vector3.Distance(agentPos, a.transform.position);
            if (d < minDist)
            {
                minDist = d;
                closest = a;
            }
        }

        if (closest == null)
        {
            return false;
        }

        worker.targetPos = closest.transform.position;
        SetTarget(closest.transform.position, MethodMov.PathMov);
        Debug.Log("DepositResource: target asignado -> " + closest.name);

        return true;
    }

    public override bool Perform(GOAP_Agent agent)
    {
        if (actionStartTime < 0f)
        {
            actionStartTime = Time.time;
            Debug.Log("DepositResource: iniciando descarga");
        }

        if (Time.time - actionStartTime < unloadDuration)
            return false;

        // Acción completada
        actionDone = true;

        // Limpiar target para la siguiente acción
        Worker worker = agent.GetComponent<Worker>();

        if (worker != null)
        {
            worker.targetPos = Vector3.zero;
        }

        WorkerController WorkerCtrlRef = GetComponent<Transform>().GetComponent<WorkerController>();
        WorkerCtrlRef.IncreaseResource();

        Debug.Log("DepositResource: descarga completada");
        return true;
    }

    public override bool IsDone(GOAP_Agent agent)
    {
        return actionDone;
    }

    public override void ResetAction()
    {
        actionDone = false;
        actionStartTime = -1f;
    }

    public override float GetCost() => unloadDuration;
}
