using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RandomWanderRB : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 2f;
    public float turnSpeed = 6f;
    public float arriveDistance = 0.7f;

    [Header("Área")]
    public Vector2 areaMin = new Vector2(-8f, -8f);
    public Vector2 areaMax = new Vector2(8f, 8f);

    [Header("Anti-paredes")]
    public float wallCheckDistance = 1.0f;   // distancia del raycast
    public LayerMask wallMask;               // pon aquí la layer "Wall"

    private Rigidbody rb;
    private Vector3 targetPoint;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        PickNewPoint();
    }

    void FixedUpdate()
    {
        Vector3 toTarget = targetPoint - rb.position;
        toTarget.y = 0f;

        if (toTarget.magnitude <= arriveDistance)
        {
            PickNewPoint();
            return;
        }

        Vector3 dir = toTarget.normalized;

        // Si hay pared enfrente, gira a una dirección libre y cambia objetivo
        if (Physics.Raycast(rb.position + Vector3.up * 0.2f, transform.forward, out _, wallCheckDistance, wallMask))
        {
            // gira un ángulo aleatorio para salir
            float angle = Random.Range(90f, 180f) * (Random.value > 0.5f ? 1f : -1f);
            transform.Rotate(0f, angle, 0f);

            // nuevo target en esa dirección para que no se quede pegado
            Vector3 newDir = transform.forward;
            targetPoint = rb.position + newDir * 4f;
            ClampTargetToArea();
            return;
        }

        // Rotación suave hacia el objetivo
        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            Quaternion smoothRot = Quaternion.Slerp(rb.rotation, targetRot, turnSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(smoothRot);
        }

        // Movimiento con físicas (no atraviesa colliders)
        Vector3 nextPos = rb.position + transform.forward * speed * Time.fixedDeltaTime;
        rb.MovePosition(nextPos);
    }

    void PickNewPoint()
    {
        float x = Random.Range(areaMin.x, areaMax.x);
        float z = Random.Range(areaMin.y, areaMax.y);
        targetPoint = new Vector3(x, rb.position.y, z);
    }

    void ClampTargetToArea()
    {
        targetPoint.x = Mathf.Clamp(targetPoint.x, areaMin.x, areaMax.x);
        targetPoint.z = Mathf.Clamp(targetPoint.z, areaMin.y, areaMax.y);
        targetPoint.y = rb.position.y;
    }
}
