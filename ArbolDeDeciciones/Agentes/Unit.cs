using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(GOAP_Agent))]
public class Unit : MonoBehaviour
{
    [Header("Movimiento y GOAP")]
    public Vector3 targetPos;
    public GOAP_Agent goapAgent;
    public List<Vector3> PathNodeTarget = new List<Vector3>();
    public Transform targetToAttack;
    public string targetAttackTagName;
    public int currentNode;

    private bool isSpeedModified = false;
    private float speedTimer = 0f;
    private float speedDuration = 0f;
    private float targetSpeed = 0f;

    private MovementController movementControllerRef;
    public MethodMov methodMov = MethodMov.None;

    private void Awake()
    {
        movementControllerRef = GetComponent<MovementController>();
        if (movementControllerRef == null)
        {
            Debug.LogError("MovementController no encontrado en Unit!");
        }
    }

    private void Update()
    {
        // Manejo de velocidad temporal
        if (isSpeedModified)
        {
            speedTimer += Time.deltaTime;
            if (speedTimer >= speedDuration)
            {
                // Restaurar velocidad original fija (8)
                movementControllerRef.Motor.speed = 8;
                isSpeedModified = false;
            }
        }
    }

    /// <summary>
    /// Cambia la velocidad temporalmente y la restaura después de 'time_' segundos sin usar Coroutine.
    /// </summary>
    /// <param name="time_">Tiempo que durará el cambio de velocidad.</param>
    /// <param name="newSpeed_">Nueva velocidad temporal.</param>
    public void relaunchTime(float time_, float newSpeedRef)
    {
        if (movementControllerRef == null) return;
        if (isSpeedModified == true) return;

        // Guardar valores para restaurar luego
        targetSpeed = newSpeedRef;
        speedDuration = time_;
        speedTimer = 0f; // Reinicia el temporizador aunque ya estuviera activo

        // Aplicar velocidad temporal
        movementControllerRef.Motor.speed = newSpeedRef;
        isSpeedModified = true;
    }
}
