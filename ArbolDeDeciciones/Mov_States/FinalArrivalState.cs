using UnityEngine;

public class FinalArrivalState : IMovementState
{
    private Vector3 finalTarget;

    public FinalArrivalState(Hex target, MovementController controller)
    {
        finalTarget = controller.SetReservedHex(target);
    }

    public void Enter(MovementController controller)
    {
        Debug.Log("Entrando a FinalArrivalState");
    }

    public void Update(MovementController controller)
    {
        controller.Motor.MoveTowards(finalTarget);

        if (controller.Motor.HasArrived(finalTarget))
        {
            controller.SetState(new IdleMovState());
        }
    }

    public void Exit(MovementController controller)
    {
        Debug.Log("Saliendo de FinalArrivalState");
    }
}