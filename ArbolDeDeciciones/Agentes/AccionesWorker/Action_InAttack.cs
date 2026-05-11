using Unity.Services.Analytics;
using UnityEngine;
using System.Collections;

public class Action_InAttack : GOAP_Action
{
    public float attackDelay; // tiempo hasta aplicar daño
    private bool attackDone = false;
    private bool speedApplied = false;
    private MovementController movCtrl = null;

    void Awake()
    {
        actionName = "InAttack";
        preconditions.Add("SearchTarget", true);
        effects.Add("InAttack", true);
    }

    public override bool RequiresInRange() => false;

    public override bool CanPerformNow(GOAP_Agent agent)
    {
        return true;
    }

    public override bool Prepare(GOAP_Agent agent)
    {
        movCtrl = agent.GetComponent<MovementController>();

        return true;
    }

    public override bool Perform(GOAP_Agent agent)
    {
        Unit unitToAttackRef = agent.GetComponent<Unit>().targetToAttack?.GetComponent<Unit>();
        if (unitToAttackRef == null) return false;

        LiveSystem liveSystem = unitToAttackRef.GetComponent<LiveSystem>();
        if (liveSystem == null) return false;

        float distance = Vector3.Distance(agent.transform.position, unitToAttackRef.transform.position);
        Debug.Log("Perform ejecutándose, distancia: " + distance);

        if (distance <= 3f)
        {
            if (!speedApplied)
            {
                Debug.LogWarning("Ralentizar");
                unitToAttackRef.relaunchTime(attackDelay, 2f);
                speedApplied = true;
                
                StartCoroutine(RetainCoroutine());
            }

            // Aplicar daño y marcar como hecho
            if (!attackDone)
            {
                Debug.LogWarning("Ataque terminado");
                liveSystem.TakeDamage(25);
                attackDone = true;
            }
        }

        return true; // acción completada pero para el GOAP sigue en true hasta IsDone()
    }

    public override bool IsDone(GOAP_Agent agent)
    {
        return attackDone;
    }

    public override void ResetAction()
    {
        if (attackDone)
        {
            attackDone = false;
            speedApplied = false;
        }
    }

    public override float GetCost() => 1f;
    private IEnumerator RetainCoroutine()
    {
        movCtrl.enabled = false;
        yield return new WaitForSeconds(attackDelay); // simplemente esperar
        Debug.LogWarning("Tiempo de retención completado: " + attackDelay + " segundos");
        attackDone = true;
        movCtrl.enabled = true;
    }
}
