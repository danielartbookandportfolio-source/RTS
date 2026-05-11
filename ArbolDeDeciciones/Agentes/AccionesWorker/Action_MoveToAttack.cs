using System.Collections.Generic;
using UnityEngine;

public class Action_MoveToAttack : GOAP_Action
{
    void Awake()
    {
        actionName = "MoveToAttack";
        effects.Add("SearchTarget", true);
    }

    public override bool RequiresInRange()
    {
        return true;
    }

    public override bool CanPerformNow(GOAP_Agent agent)
    {
        Unit unitRef = agent.GetComponent<Unit>();

        if (unitRef.targetToAttack == null)
        {
            return false;
        }
        return true;
    }

    public override bool Prepare(GOAP_Agent agent)
    {
        Unit unitRef = agent.GetComponent<Unit>();
        if (unitRef == null)
        {
            Debug.LogError("GOAP Prepare: Unit component missing!");
            return false;
        }

        if (string.IsNullOrEmpty(unitRef.targetAttackTagName))
        {
            Debug.LogWarning("GOAP Prepare: targetAttackTagName no asignado!");
            return false;
        }

        GameObject[] targets = GameObject.FindGameObjectsWithTag(unitRef.targetAttackTagName);

        if (targets == null || targets.Length == 0)
        {
            return false;
        }

        // Buscar el objetivo más cercano
        Vector3 myPos = agent.transform.position;
        float minDistSqr = float.MaxValue;
        GameObject closestTarget = null;

        for (int i = 0; i < targets.Length; i++)
        {
            GameObject target = targets[i];
            if (target == null) continue;

            Vector3 targetPos = target.transform.position;

            Vector3 diff = targetPos - myPos;
            float distSqr = diff.sqrMagnitude;

            if (distSqr < minDistSqr)
            {
                minDistSqr = distSqr;
                closestTarget = target;
            }
        }

        if (closestTarget == null)
        {
            Debug.LogWarning("GOAP Prepare: closestTarget es null, acción cancelada");
            return false;
        }
        // Asignar el target
        SetTarget(closestTarget.transform.position, MethodMov.PathMov);
        unitRef.targetToAttack = closestTarget.transform;

        return true;
    }

    public override bool Perform(GOAP_Agent agent)
    {
        return true;
    }

    public override bool IsDone(GOAP_Agent agent)
    {
        return true;
    }

    public override void ResetAction()
    {
    }

    public override float GetCost()
    {
        return 1f;
    }
}
