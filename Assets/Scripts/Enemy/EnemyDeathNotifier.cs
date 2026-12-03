using UnityEngine;

public class EnemyDeathNotifier : MonoBehaviour
{
    private WaveManager _waveManager;

    public void Init(WaveManager waveManager, float health, float damage, float speed)
    {
        _waveManager = waveManager;

        if (TryGetComponent(out DummyEnemy enemy))
        {
            enemy.Initialize(health, damage, speed);
        }
    }

    private void OnDestroy()
    {
        if (_waveManager != null)
        {
            _waveManager.OnEnemyKilled();
        }
    }
}