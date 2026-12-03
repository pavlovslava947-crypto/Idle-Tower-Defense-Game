using System;
using UnityEngine;

public class TowerHealth : MonoBehaviour, IDamageable
{
    public event Action<float, float> OnHealthChanged; 
    public event Action OnTowerDestroyed;

    [Header("Ссылки на систему прокачки")]
    [SerializeField] private PlayerStats playerStats;

    public float maxHealth;
    public float CurrentHealth { get; private set; }

    private void Start()
    {
        if (playerStats != null)
        {
            maxHealth = playerStats.GetStat(StatType.Health);

            playerStats.OnStatChanged += HandleStatChanged;
        }
        else
        {
            Debug.LogError("[TowerHealth] Не назначена ссылка на PlayerStats!");
            maxHealth = 100f; 
        }

        CurrentHealth = maxHealth;
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    private void OnDestroy()
    {
       playerStats.OnStatChanged -= HandleStatChanged;
    }

    private void HandleStatChanged(StatType statType, float newValue)
    {
        if (statType == StatType.Health)
        {
            float oldMax = maxHealth;
            maxHealth = newValue;

            float increase = maxHealth - oldMax;

            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + increase);

            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
            Debug.Log($"[TowerHealth] Здоровье улучшено! Максимум: {maxHealth}, Текущее: {CurrentHealth}");
        }
    }

    public void TakeDamage(float amount)
    {
        if (CurrentHealth <= 0) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        Debug.Log($"[Tower] Получен урон: {amount}. Осталось HP: {CurrentHealth}");
        

        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if(CurrentHealth <= 0 || amount <= 0 || CurrentHealth >= maxHealth) return;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth += amount);

        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }

    private void Die()
    {
        Debug.Log("[Tower] Башня уничтожена! Game Over.");
        AdManager.Instance.AdCall();
        OnTowerDestroyed?.Invoke();
       
        Destroy(gameObject);
    }
}