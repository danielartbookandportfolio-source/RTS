public interface IMovementState
{
    void Enter(MovementController controller);
    void Update(MovementController controller);
    void Exit(MovementController controller);
}