using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(GOAP_Agent))]
public class Enemy : Unit
{
    public LiveSystem liveSystemRef;
    public ResourceContract resourceContract = null;
    public bool inAttackBool;

    void Start()
    {
        goapAgent = GetComponent<GOAP_Agent>();

        // Inicialmente si tiene recurso asignado, generar plan normal
        goapAgent.SetGoalState(
            new Dictionary<string, bool> { { "NextNodeActive", true } }
        );

        goapAgent.Replan();
    }

    // ---------------- RESET STATE ----------------
    public void ClearGoalListState()
    {
        goapAgent.ClearPlan();       // limpia plan pendiente
        goapAgent.ClearGoalState();  // limpia goals activos

        // Reset worldState relevante
        goapAgent.worldState["MovePrepared"] = false;
        goapAgent.worldState["InFormationPos"] = false;
        goapAgent.worldState["NextNodeActive"] = false;
        goapAgent.worldState["SearchTarget"] = false;
        goapAgent.worldState["InAttack"] = false;


        targetPos = Vector3.zero;

        if (resourceContract != null)
        {
            resourceContract.Release();
            resourceContract = null;
        }
    }

    // ---------------- MOVE MODE ----------------
    public void SetMouseFormationAction(Vector3 mouseDestinePos)
    {
        ClearGoalListState(); // primero limpiar todo

        targetPos = mouseDestinePos;

        goapAgent.SetGoalState(
            new Dictionary<string, bool> { { "InFormationPos", true } }
        );

        goapAgent.Replan(); // Genera plan automáticamente para mover
        Debug.Log("Worker: move to position -> " + targetPos);
    }
    public void SetPathNodeToMove(Vector3 nextNodeToMove_)
    {
        if (inAttackBool) return;

        ClearGoalListState(); // primero limpiar todo

        PathNodeTarget.Add(nextNodeToMove_);

        goapAgent.SetGoalState(
            new Dictionary<string, bool> { { "NextNodeActive", true } }
        );

        goapAgent.Replan(); // Genera plan automáticamente para mover
    }
    public void SetMoveToAttack(string targetAttackTagName_)
    {
        ClearGoalListState(); // primero limpiar

        inAttackBool = true;
        targetAttackTagName = targetAttackTagName_;

        goapAgent.SetGoalState(
            new Dictionary<string, bool> { { "InAttack", true } }
        );

        goapAgent.Replan();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BulletTag"))
        {
            Debug.LogWarning("EnemyTakeDamage");
            liveSystemRef.TakeDamage(25);
        }
    }

}
