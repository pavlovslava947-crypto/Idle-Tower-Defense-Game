using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;

    public bool ProcessUpgrade(StatType statType, int cost, float upgradeValue)
    {
        if (CurrencyManager.Instance.TrySpend(cost))
        {
            playerStats.IncreaseStat(statType, upgradeValue);
            return true; 
        }

        Debug.LogWarning("Не хватает валюты для покупки!");
        return false; 
    }
}