using UnityEngine;

public class DirectMovState : IMovementState
{
    private Vector3 target;

    public DirectMovState(Vector3 target)
    {
        this.target = target;
    }

    public void Enter(MovementController controller)
    {
        Debug.Log("Entrando a DirectMovState");
    }

    public void Update(MovementController controller)
    {
        controller.Motor.MoveTowards(target);

        if (controller.Motor.HasArrived(target))
        {
            controller.SetState(new IdleMovState());
        }
    }

    public void Exit(MovementController controller)
    {
        Debug.Log("Saliendo de DirectMovState");
    }
}