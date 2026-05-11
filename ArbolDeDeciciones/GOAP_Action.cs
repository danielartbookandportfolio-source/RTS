using System.Collections.Generic;
using UnityEngine;

public abstract class GOAP_Action : MonoBehaviour
{
    public string actionName;
    public Dictionary<string, bool> preconditions = new Dictionary<string, bool>();
    public Dictionary<string, bool> effects = new Dictionary<string, bool>();
    public Dictionary<string, bool> preconditionsPriority = new Dictionary<string, bool>();

    protected bool targetAssigned = false;
    protected Vector3 targetPosition;
    protected MethodMov pathMethod = MethodMov.PathMov;

    // --- Clave: si la acción requiere estar en rango
    public virtual bool RequiresInRange() => false;

    // --- Métodos que cada acción puede sobreescribir
    public virtual bool CanPerformNow(GOAP_Agent agent) => true;
    public virtual bool Prepare(GOAP_Agent agent) => true;

    // --- Métodos abstractos que cada acción debe implementar
    public abstract bool Perform(GOAP_Agent agent);
    public abstract bool IsDone(GOAP_Agent agent);
    public abstract float GetCost();
    public abstract void ResetAction();

    protected void SetTarget(Vector3 position, MethodMov method)
    {
        targetAssigned = true;
        targetPosition = position;
        pathMethod = method;
    }

    public bool HasTarget() => targetAssigned;
    public Vector3 GetTargetPosition() => targetPosition;
    public MethodMov GetPathMethod() => pathMethod;
}
