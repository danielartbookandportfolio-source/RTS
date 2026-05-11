using System.Collections.Generic;
using UnityEngine;

public class PathDirectMoveState : IMovementState
{
    private List<Hex> path;
    private int currentIndex;
    private Vector3 finalTarget;

    public PathDirectMoveState(List<Hex> path, Vector3 finalTargetRef)
    {
        this.path = path;
        this.currentIndex = 0;
        finalTarget = finalTargetRef;
    }

    public void Enter(MovementController controller)
    {
        Debug.Log("Entrando a PathMoveState");

        if (path == null || path.Count == 0)
        {
            controller.SetState(new IdleMovState());
        }
    }

    public void Update(MovementController controller)
    {
        if (path == null || path.Count == 0)
            return;

        if (currentIndex >= path.Count)
        {
            OnPathFinished(controller);
            return;
        }

        Vector3 target = path[currentIndex].worldPos;

        controller.Motor.MoveTowards(target);

        if (controller.Motor.HasArrived(target))
        {
            currentIndex++;
        }

        if (currentIndex >= path.Count - 1)
        {
            OnPathFinished(controller);
        }
    }

    private void OnPathFinished(MovementController controller)
    {
        // IMPORTANTE: no ir directo a Idle
        controller.SetState(new DirectMovState(finalTarget));
    }

    public void Exit(MovementController controller)
    {
        Debug.Log("Saliendo de PathMoveState");
    }
}