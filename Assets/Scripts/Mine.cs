using UnityEngine;

public class Mine : MonoBehaviour
{
    public int damage = 10;
    public AudioClip hurtClip;     // sonido de herido
    public float destroyAfter = 30f; // para no llenar infinito

    void Start()
    {
        Destroy(gameObject, destroyAfter);
    }

    private void OnTriggerEnter(Collider other)
    {
        Health hp = other.GetComponent<Health>();
        if (hp != null)
        {
            hp.TakeDamage(damage);

            // reproduce sonido en la posición (no necesitas AudioSource en la mina)
            if (hurtClip != null)
                AudioSource.PlayClipAtPoint(hurtClip, transform.position, 1f);

            Destroy(gameObject);
        }
    }
}
