using System.Collections.Generic;
using UnityEngine;

public class MovementController: MonoBehaviour
{
    private IMovementState currentState;

    public MovementMotor Motor;

    private Hex reservedHex = null;

    void Awake()
    {
        if (Motor == null)
            Motor = GetComponent<MovementMotor>();
    }

    public void SetState(IMovementState newState)
    {
        if (currentState != null)
            currentState.Exit(this);

        currentState = newState;

        if (currentState != null)
            currentState.Enter(this);
    }

    void Update()
    {
        if (currentState != null)
            currentState.Update(this);
    }

    void OnDisable()
    {
        if (currentState != null)
        {
            currentState.Exit(this);
            currentState = null;
        }
    }
    public void MoveTo(Vector3 goalPos, Hex startHex = null, Hex goalHex = null, MethodMov methodRef = MethodMov.None)
    {
        if (methodRef == MethodMov.None)
        {
            Debug.Log("MethodMov no valido");
            return;
        }

        switch (methodRef)
        {
            case MethodMov.DirectMov:
                if (goalHex == null)
                    return;

                MoveToDirect(goalHex.worldPos);
                break;

            case MethodMov.PathMov:
                if (startHex == null || goalHex == null)
                    return;

                MoveToPath(startHex, goalHex);
                break;

            case MethodMov.PathDirectMov:
                if (startHex == null || goalHex == null || goalPos == null)
                    return;

                MoveToPathDirect(startHex, goalHex, goalPos);
                break;
        }
    }

    // =========================
    // INTENCIONES (API LIMPIA)
    // =========================

    public void MoveToDirect(Vector3 position)
    {
        ReleaseReservedHex();
        SetState(new DirectMovState(position));
    }
    public void MoveToPath(Hex startHex, Hex goalHex)
    {
        if (startHex == null || goalHex == null)
            return;

        ReleaseReservedHex();

        List<Hex> path = DijkstraPathfinder.FindPath(
            startHex,
            goalHex,
            LevelGeneration.Instance
        );

        if (path == null || path.Count == 0)
            return;

        SetState(new PathMoveState(path));
    }
    public void MoveToPathDirect(Hex startHex, Hex goalHex, Vector3 goalPos)
    {
        if (startHex == null || goalHex == null)
            return;

        ReleaseReservedHex();

        List<Hex> path = DijkstraPathfinder.FindPath(
            startHex,
            goalHex,
            LevelGeneration.Instance
        );

        if (path == null || path.Count == 0)
            return;

        SetState(new PathDirectMoveState(path, goalPos));
    }

    private void ReleaseReservedHex()
    {
        if (reservedHex != null)
        {
            reservedHex.ReleaseSlot(gameObject);
            reservedHex = null;
        }
    }
    public Vector3 SetReservedHex(Hex hexRef)
    {
        Vector3 slotPos = Vector3.zero;

        if (hexRef != null)
        {
            slotPos = hexRef.ReserveSlot(gameObject);
        }

        reservedHex = hexRef;

        return slotPos;
    }
}