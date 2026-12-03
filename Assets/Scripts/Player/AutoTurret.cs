using UnityEngine;

[RequireComponent(typeof(TargetSearcher))]
public class AutoTurret : MonoBehaviour
{
    [Header("Зависимости")]
    [SerializeField] private PlayerStats playerStats;

    [Header("Параметры стрельбы (Базовые/Фоллбэк)")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float fireRate = 2f; 
    [SerializeField] private LayerMask enemyLayer;

    [Header("Точки и визуал")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private Transform rotatablePart; 
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Визуализация Gizmos")]
    [SerializeField] private float gizmoRayDuration = 0.1f; 

    private TargetSearcher _targetSearcher;
    private float _fireCooldown;
    private Vector3 _lastRayStart;
    private Vector3 _lastRayEnd;
    private float _gizmoTimer;

    private void Awake()
    {
        _targetSearcher = GetComponent<TargetSearcher>();
    }

    private void Start()
    {
        if (playerStats != null)
        {
            playerStats.OnStatChanged += HandleStatChanged;
            UpdateStats(); 
        }
    }

    private void OnDestroy()
    {
        // Обязательно отписываемся от события при уничтожении объекта
        if (playerStats != null)
        {
            playerStats.OnStatChanged -= HandleStatChanged;
        }
    }

    private void HandleStatChanged(StatType statType, float newValue)
    {
        UpdateStats();
    }

    private void UpdateStats()
    {
        if (playerStats == null) return;

        damage = playerStats.GetStat(StatType.Damage);
        fireRate = playerStats.GetStat(StatType.FireRate);
    }

    private void Update()
    {
        _fireCooldown -= Time.deltaTime;

        Transform target = _targetSearcher.GetNearestTarget(transform.position);

        if (target == null) return;

        RotateTowards(target.position);

       
        if (_fireCooldown <= 0f)
        {
            Shoot(target);
            _fireCooldown = fireRate > 0f ? 1f / fireRate : 0.5f;
        }

        if (_gizmoTimer > 0)
        {
            _gizmoTimer -= Time.deltaTime;
        }
    }

    private void RotateTowards(Vector3 targetPosition)
    {
        if (rotatablePart == null) return;

        Vector3 direction = (targetPosition - rotatablePart.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            rotatablePart.rotation = Quaternion.Slerp(rotatablePart.rotation, lookRotation, Time.deltaTime * rotationSpeed);
        }
    }

    private void Shoot(Transform target)
    {
        Vector3 origin = firePoint != null ? firePoint.position : transform.position;

        Vector3 targetAimPosition = target.position;
        if (target.TryGetComponent<ITargetable>(out var targetable))
        {
            targetAimPosition = targetable.AimPosition;
        }

        Vector3 direction = (targetAimPosition - origin).normalized;

        _lastRayStart = origin;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, _targetSearcher.AttackRange, enemyLayer))
        {
            _lastRayEnd = hit.point;

            if (hit.collider.TryGetComponent<IDamageable>(out var damageable))
            {
                damageable.TakeDamage(damage);
            }

        }
        else
        {
            _lastRayEnd = origin + direction * _targetSearcher.AttackRange;
        }

        _gizmoTimer = gizmoRayDuration;
    }

    private void OnDrawGizmos()
    {
        if (_gizmoTimer > 0)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(_lastRayStart, _lastRayEnd);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(_lastRayEnd, 0.2f);
        }
    }
}