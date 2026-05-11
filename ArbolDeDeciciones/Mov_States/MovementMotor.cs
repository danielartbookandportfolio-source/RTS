using UnityEngine;

public class MovementMotor : MonoBehaviour
{
    public float speed = 8f;
    public float arriveDistance = 0.25f;

    private Vector3 currentVelocity;

    // Estado interno de llegada
    private bool isArrived;

    // Acceso externo
    public bool IsArrived
    {
        get { return isArrived; }
    }

    public void MoveTowards(Vector3 target)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0f;

        float dist = dir.magnitude;

        // Si ya llego, marca estado y no mueve
        if (dist < arriveDistance)
        {
            isArrived = true;
            return;
        }

        isArrived = false;

        Vector3 move = dir / dist;

        transform.position += move * speed * Time.deltaTime;

        if (move != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(move),
                Time.deltaTime * 10f
            );
        }
    }

    public bool HasArrived(Vector3 target)
    {
        Vector3 d = target - transform.position;
        d.y = 0f;

        return d.sqrMagnitude <= arriveDistance * arriveDistance;
    }

    public void Stop()
    {
        currentVelocity = Vector3.zero;
        isArrived = true;
    }
}