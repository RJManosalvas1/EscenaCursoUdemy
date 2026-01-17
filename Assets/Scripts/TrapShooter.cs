using UnityEngine;

public class TrapShooter : MonoBehaviour
{
    [Header("Refs")]
    public Transform firePoint;
    public GameObject projectilePrefab;
    public Transform player;

    [Header("Shoot")]
    public float shootInterval = 1.0f;

    private float t;

    void Update()
    {
        if (firePoint == null || projectilePrefab == null || player == null) return;

        // Rotar hacia el jugador (solo eje Y)
        Vector3 look = player.position - transform.position;
        look.y = 0f;
        if (look.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(look);

        t += Time.deltaTime;
        if (t >= shootInterval)
        {
            t = 0f;
            Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        }
    }
}
