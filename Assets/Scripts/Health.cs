using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    public int CurrentHealth { get; private set; }

    public event Action<int, int> OnHealthChanged; 

    void Start()
    {
        CurrentHealth = maxHealth;
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        CurrentHealth = Mathf.Max(CurrentHealth - amount, 0);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (CurrentHealth == 0)
        {
            Debug.Log("Player muerto (puedes reiniciar la escena aquí).");
        }
        if (CurrentHealth == 0)
        {
            var go = FindObjectOfType<GameOverUI>();
            if (go != null) go.ShowGameOver();
        }

    }

    public void Heal(int amount)
    {
        CurrentHealth = Mathf.Min(CurrentHealth + amount, maxHealth);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        if (CurrentHealth == 0)
        {
            var go = FindObjectOfType<GameOverUI>();
            if (go != null) go.ShowGameOver();
        }

    }
}
