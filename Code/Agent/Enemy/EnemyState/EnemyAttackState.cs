using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackState : EnemyState
{
    public EnemyAttackState(Enemy enemy, EnemyStateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }
    
    public override void Enter()
    {
        base.Enter();
        if (_enemy.DamageCasterCompo.CastDamage(Vector2.up, _enemy.attackDamage, _enemy.knockbackPower)
            || _enemy.DamageCasterCompo.CastDamage(Vector2.down, _enemy.attackDamage, _enemy.knockbackPower)
            || _enemy.DamageCasterCompo.CastDamage(Vector2.left, _enemy.attackDamage, _enemy.knockbackPower)
            || _enemy.DamageCasterCompo.CastDamage(Vector2.right, _enemy.attackDamage, _enemy.knockbackPower))
        {
            if (_enemy.IsDead == false)
                _enemy.HandleSpriteFlip(_enemy.moveDir.x);
        }
        _stateMachine.ChangeState(EnemyEnum.Idle);

    }

    public override void Exit()
    {
        _enemy.lastAttackTime = Time.time;
        base.Exit();
    }
}
