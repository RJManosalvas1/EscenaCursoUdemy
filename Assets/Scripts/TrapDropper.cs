using UnityEngine;

public class TrapDropper : MonoBehaviour
{
    public GameObject minePrefab;
    public float dropInterval = 1.2f;
    public float yOffset = 0.2f;

    private float t;

    void Update()
    {
        if (minePrefab == null) return;

        t += Time.deltaTime;
        if (t >= dropInterval)
        {
            t = 0f;
            DropMine();
        }
    }

    void DropMine()
    {
        Vector3 pos = transform.position;
        pos.y = yOffset;
        Instantiate(minePrefab, pos, Quaternion.identity);
    }
}
