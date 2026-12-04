using UnityEngine;
using UnityEngine.AI; 

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    [Header("Атака")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackInterval = 1.0f;
    [SerializeField] private float attackRange = 2.0f;
    [Header("Анимация")]
    [SerializeField] private float runThreshold = 4.0f;
    private ZombieAnimation _anim;


    private float _nextAttackTime;
    private Transform _towerTarget;
    private IDamageable _towerDamageable;
    private NavMeshAgent _agent;
    private bool _isAttacking = false;
    private float _attackTimer;
    private TowerHealth _towerHealth;
    private bool _towerIsDie = false;

    private void Awake()
    {
        if (_towerIsDie) return;

        _agent = GetComponent<NavMeshAgent>();
        _anim = GetComponent<ZombieAnimation>();
        
    }

    private void Start()
    {
        if (_towerIsDie) return;

        GameObject towerObj = GameObject.FindGameObjectWithTag("Tower");
        _towerHealth = towerObj.GetComponent<TowerHealth>();

        _towerHealth.OnTowerDestroyed += OnTowerDie;

        if (towerObj != null)
        {
            _towerTarget = towerObj.transform;
            _towerDamageable = towerObj.GetComponent<IDamageable>();

            _agent.SetDestination(_towerTarget.position);
        }
        else
        {
            Debug.LogError("[EnemyAI] Враг не нашел башню! Убедитесь, что у башни стоит Tag 'Tower'.");
        }
    }

    public void SetStats(float newDamage, float newSpeed)
    {
        damage = newDamage;

        if (_agent != null)
        {
            _agent.speed = newSpeed;
        }

        if(_anim != null)
        {
            float animMultiplier = newSpeed > runThreshold ? (newSpeed / runThreshold) : 1f;
            _anim.SetAnimSpeed(animMultiplier);
        }
    }

    private void Update()
    {
        if (_towerIsDie) return;

        if (_towerTarget == null || _towerDamageable == null) return;

        _anim.SetSpeed(_agent.velocity.magnitude);

        if (_isAttacking)
        {
            _agent.isStopped = true;
            RotateTowardsOnly(_towerTarget.position);

            _attackTimer += Time.deltaTime;
            if (_attackTimer >= attackInterval)
            {
                _attackTimer = 0f;
                _towerDamageable.TakeDamage(damage);
                _anim.SetPunch();
            }

            return; 
        }

        float distance = Vector3.Distance(transform.position, _towerTarget.position);

        if (distance <= attackRange)
        {
            _isAttacking = true;
            _agent.isStopped = true;
        }
    }

    private void RotateTowardsOnly(Vector3 targetPosition)
    {
        transform.LookAt(_towerTarget);
        
    }

    private void OnTowerDie()
    {
        _towerIsDie = true;
    }

    private void OnDestroy()
    {
        _towerHealth.OnTowerDestroyed -= OnTowerDie;
    }
}