using System.Collections.Generic;
using UnityEngine;

public class PathMoveState : IMovementState
{
    private List<Hex> path;
    private int currentIndex;

    public PathMoveState(List<Hex> path)
    {
        this.path = path;
        this.currentIndex = 0;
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
        controller.SetState(new FinalArrivalState(path[path.Count - 1], controller));
    }

    public void Exit(MovementController controller)
    {
        Debug.Log("Saliendo de PathMoveState");
    }
}