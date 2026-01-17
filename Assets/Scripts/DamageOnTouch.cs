using UnityEngine;

public class DamageOnTouch : MonoBehaviour
{
    public int damage = 10;

    private void OnTriggerEnter(Collider other)
    {
        Health hp = other.GetComponent<Health>();
        if (hp != null)
            hp.TakeDamage(damage);
    }
}
