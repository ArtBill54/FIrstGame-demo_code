using UnityEngine;
using UnityEngine.Events;

public class Enemy_Health_Controller : MonoBehaviour
{
    [SerializeField] private float currentHealth;
    [SerializeField] private float maximumHealth;

    public float RemainHealthPercentage
    {
        get { return currentHealth / maximumHealth; }
    }

    public UnityEvent OnDied;
    public UnityEvent OnDamaged;
    public UnityEvent OnHealthChanged;

    public void TakeDamage(float damageAmount)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damageAmount;
        OnHealthChanged.Invoke();

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            OnDied.Invoke();
        }
        else
        {
            OnDamaged.Invoke();
        }
    }

    public void Die()
{
    Destroy(gameObject);
}

}