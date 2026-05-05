using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Player : Agent
{
    [field: SerializeField] public InputReader inputKey { get; private set; }

    private LayerMask _wallLayer;
    private LayerMask _enemyLayer;

    public int attackDamage, knockbackPower;
    
    [Header("--GameOver--")]
    public UnityEvent FinalDeadEvent;

    private Transform _fireAttackChecker;
    


    protected override void Awake()
    {
        base.Awake();

        DamageCasterCompo = transform.Find("DamageCaster").GetComponent<DamageCaster>();
        _fireAttackChecker = transform.Find("AttackChecker");
        _wallLayer = LayerMask.GetMask("Wall");
        _enemyLayer = LayerMask.GetMask("Enemy");
    }

    private void OnEnable()
    {
        inputKey.OnMoveKeyDown += HandleMovement;
        _fireAttackChecker.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        inputKey.OnMoveKeyDown -= HandleMovement;
    }

    public void DeadAnimEndTrigger()
    {
        FinalDeadEvent?.Invoke();
    }

    private void HandleMovement()
    {
        if (IsMoved) return;

        HandleSpriteFlip(inputKey.MoveVec.x);

        if (DamageCasterCompo.CastDamage(inputKey.MoveVec * 0.85f, attackDamage, knockbackPower))
        {
            IsMoved = false;
        }

        if (RayCheckerCompo.WhatRayCatch(inputKey.MoveVec, 0.8f, _wallLayer).collider) return;
        if (RayCheckerCompo.WhatCircleRayCatch(inputKey.MoveVec, 0.4f)) return;

        MovementCompo.SetMovement((Vector3)inputKey.MoveVec + transform.position);
    }
    
#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.84f);
        Gizmos.color = Color.white;
    }
#endif
}