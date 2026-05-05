using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class EnemyChaseState : EnemyState
{
    private Vector2 dir;
    private bool _isMoveCast;

    public EnemyChaseState(Enemy enemy, EnemyStateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        
        _enemy.moveDir = _enemy.EnemyAl.FollowAsState(_enemy.transform, _enemy.targetTrm, _enemy.WallLayer);
        
        if (_enemy.IsDead == false)
            _enemy.HandleSpriteFlip(_enemy.moveDir.x);
        
        _enemy.MovementCompo.SetMovement((Vector3)_enemy.moveDir + _enemy.transform.position);
    }

    public override void UpdateState()
    {
        base.UpdateState();
        
        if (!_enemy.IsMoved)
            _stateMachine.ChangeState(EnemyEnum.Idle);
        Debug.DrawRay(_enemy.transform.position, dir * 1f, Color.red);
    }
}
