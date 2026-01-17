using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject prefab;
    public float interval = 2f;
    public Vector2 range = new Vector2(8f, 8f);

    float t;

    void Update()
    {
        t += Time.deltaTime;
        if (t >= interval)
        {
            t = 0f;
            Vector3 pos = new Vector3(
                Random.Range(-range.x, range.x),
                0.5f,
                Random.Range(-range.y, range.y)
            );
            Instantiate(prefab, pos, Quaternion.identity);
        }
    }
}
