using UnityEngine;

public class Action_SearchResource : GOAP_Action
{
    private bool done = false;
    private Transform targetRef;

    void Awake()
    {
        actionName = "SearchResource";

        effects.Add("resourceFound", true);
    }

    public override bool RequiresInRange() => false;

    public override bool CanPerformNow(GOAP_Agent agent)
    {
        Worker workerRef = agent.GetComponent<Worker>();

        if (workerRef.GetResourceContract() == null)
        {
            return false;
        }

        return true;
    }

    public override bool Prepare(GOAP_Agent agent)
    {
        Worker workerRef = agent.GetComponent<Worker>();

        if (workerRef == null || workerRef.resourceType == ResourceType.None)
        {
            return false;
        }

        if (workerRef.GetResourceContract() == null)
        {
            string currentTag = "";

            switch (workerRef.resourceType)
            {
                case ResourceType.Wood:
                    currentTag = "WoodStructureTag";
                    break;

                case ResourceType.Stone:
                    currentTag = "StoneStructureTag";
                    break;

                case ResourceType.Food:
                    currentTag = "FarmTag";
                    break;

                default:
                    return false;
            }

            GameObject[] resources = GameObject.FindGameObjectsWithTag(currentTag);

            if (resources == null || resources.Length == 0)
            {
                Debug.Log("No se encontraron recursos");
                return false;
            }

            // Buscar recurso más cercano
            GameObject closest = null;
            float minDist = float.MaxValue;
            Vector3 agentPos = agent.transform.position;

            foreach (GameObject res in resources)
            {
                if (res == null)
                {
                    Debug.LogError("Recurso null detectado");
                    continue;
                }

                float d = Vector3.Distance(agentPos, res.transform.position);

                if (d < minDist)
                {
                    ResourceReservation reservation = res.GetComponent<ResourceReservation>();

                    if (reservation != null)
                    {
                        if (reservation.HasFreeSlot())
                        {
                            minDist = d;
                            closest = res;
                        }
                    }
                    else
                    {
                        minDist = d;
                        closest = res;
                    }
                }
            }

            if (closest == null)
            {
                Debug.LogWarning("No se encontro recurso disponible " + currentTag);
                return false;
            }

            Debug.Log("SearchResource: Recurso encontrado " + closest.transform.position);

            ResourceReservation resRef = closest.GetComponent<ResourceReservation>();

            if (resRef != null)
            {
                workerRef.SetResourceContract(resRef.TryReserve(workerRef.gameObject));
            }

            targetRef = closest.transform;
        }

        workerRef.targetPos = targetRef.position;

        return true;
    }

    public override bool Perform(GOAP_Agent agent)
    {
        done = true;
        Debug.Log("SearchResource: Perform completado -> " + agent.GetComponent<Worker>().resourceType);
        return true;
    }

    public override bool IsDone(GOAP_Agent agent)
    {
        return done;
    }

    public override void ResetAction()
    {
        done = false;
    }

    public override float GetCost() => 1f;
}