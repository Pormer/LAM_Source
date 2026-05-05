using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public enum EnemyEnum
{
    Spawn,
    Idle,
    Move,
    Chase,
    Attack,
    Hit,
    Dead
}

public abstract class Enemy : Agent
{
    public UnityEvent FinalDeadEvent;
    public UnityEvent AngryEvent;


    public EnemyAlgorithm EnemyAl { get; protected set; }
    
    [Header("attack Setting")] 
    public float detectRedius;

    public float attackRadius, attackCooldown, knockbackPower;

    public int attackDamage;
    //public LayerMask whatIsPlayer;
    public ContactFilter2D contactPlayerFilter;
    public ContactFilter2D contactEnemyFilter;

    
    [HideInInspector] public Transform targetTrm;
    [HideInInspector] public Vector2 moveDir;
    [HideInInspector] public float lastAttackTime;

    private bool _isAttackMode;

    public bool IsAttackMode
    {
        get => _isAttackMode;
        set
        {
            _isAttackMode = value;
            if (_isAttackMode) AngryEvent?.Invoke();
        }
    }
    
    [field: SerializeField] public LayerMask EnemyLayer { get; protected set; }
    [field: SerializeField] public LayerMask WallLayer { get; protected set; }
    public bool CanStateChangeable { get; protected set; } = true;
    private Collider2D[] _playerColliders;
    private Collider2D[] _enemyColliders;
    private Collider2D _thisCollider;
    

    protected override void Awake()
    {
        base.Awake();
        EnemyAl = GetComponent<EnemyAlgorithm>();
        DamageCasterCompo = transform.Find("DamageCaster").GetComponent<DamageCaster>();
        EnemyLayer = LayerMask.NameToLayer("Enemy");

        _thisCollider = GetComponent<Collider2D>();
        _playerColliders = new Collider2D[1];
        _enemyColliders = new Collider2D[2];
        
    }
    
    public Collider2D GetPlayerInRange()
    {
        int count = Physics2D.OverlapCircle(transform.position, detectRedius, contactPlayerFilter, _playerColliders);
        
        return count > 0 ? _playerColliders[0] : null;
    }
    
    public Collider2D GetEnemyInRange()
    {
        int count = Physics2D.OverlapCircle(transform.position, 0.4f, contactEnemyFilter, _enemyColliders);

        for (int i = 0; i < _enemyColliders.Length; i++)
        {
            if (_enemyColliders[i] == _thisCollider)
            {
                _enemyColliders[i] = null;
            }
        }
        if (_enemyColliders[0] == _thisCollider)
        {
            return _enemyColliders[1];
        }
        
        return _enemyColliders[0];
    }

    public void SetDead(bool value)
    {
        IsDead = value;
        CanStateChangeable = !value;
    }

    public virtual void Attack()
    {
        DamageCasterCompo.CastDamage(moveDir, attackDamage, knockbackPower);
    }

    public virtual void OnAngryEvent()
    {
        AngryEvent?.Invoke();
    }
    
    public abstract void AnimationEndTrigger();
    
#if UNITY_EDITOR
    protected void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, detectRedius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(Vector2.zero, 0.4f);
        Gizmos.color = Color.white;
    }
#endif
}