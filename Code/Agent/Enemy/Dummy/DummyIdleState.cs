using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DummyIdleState : EnemyState
{
    public DummyIdleState(Enemy enemy, EnemyStateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }
    
    public override void Enter()
    {
        base.Enter();
        _enemy.MovementCompo.StopImmediately();
        GameManager.Instance.OnMoveEvent += HandleChangeMove;
    }

    private void HandleChangeMove()
    {
        _enemy.IsAttackMode = !_enemy.IsAttackMode;

        if (_enemy.IsDead == false)
            _enemy.HandleSpriteFlip(_enemy.moveDir.x);
    }

    private void OnAttack()
    {
        if (_enemy.DamageCasterCompo.CastDamage(Vector2.up, _enemy.attackDamage, _enemy.knockbackPower)
            || _enemy.DamageCasterCompo.CastDamage(Vector2.down, _enemy.attackDamage, _enemy.knockbackPower)
            || _enemy.DamageCasterCompo.CastDamage(Vector2.left, _enemy.attackDamage, _enemy.knockbackPower)
            || _enemy.DamageCasterCompo.CastDamage(Vector2.right, _enemy.attackDamage, _enemy.knockbackPower))
        {
            if (_enemy.IsDead == false)
                _enemy.HandleSpriteFlip(_enemy.moveDir.x);
        }
    }

    public override void UpdateState()
    {
        base.UpdateState();

        Collider2D player = _enemy.GetPlayerInRange();

        if (player != null && _enemy.targetTrm == null)
        {
            _enemy.targetTrm = player.transform;
        }
        
        if (!_enemy.IsAttackMode) return;
        //if (!_enemy.RayCheckerCompo.WhatCircleRayCatch(Vector2.zero, 0.84f)) return;
        OnAttack();
    }

    public override void Exit()
    {
        base.Exit();
        GameManager.Instance.OnMoveEvent -= HandleChangeMove;
    }
}
