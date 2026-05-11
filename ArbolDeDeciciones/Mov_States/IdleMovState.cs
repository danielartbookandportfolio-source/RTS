using UnityEngine;

public class IdleMovState : IMovementState
{
    public void Enter(MovementController controller)
    {
        Debug.Log("Entrando a IdleMovState");

        // IMPORTANTE: aquí aseguras que no hay movimiento residual
        controller.Motor.Stop(); // si no tienes Stop, lo agregamos luego
    }

    public void Update(MovementController controller)
    {
        // Estado pasivo:
        // - espera órdenes externas
        // - no mueve al personaje

        // Ejemplo futuro:
        // if (controller.HasNewCommand)
        //     controller.SetState(new DirectMoveState(target));
    }

    public void Exit(MovementController controller)
    {
        Debug.Log("Saliendo de IdleMovState");
    }
}