using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class EnemyMoveState : EnemyState
{
    private Vector2 _dir;
    private bool _isMoveCast;


    public EnemyMoveState(Enemy enemy, EnemyStateMachine stateMachine, string animBoolName) : base(enemy, stateMachine,
        animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        List<Vector2> nextVecList = new List<Vector2>();
        
        _enemy.moveDir = _enemy.EnemyAl.DefaultState();
        
        _isMoveCast = _enemy.RayCheckerCompo.WhatRayCatch(_enemy.moveDir, 1f, _enemy.WallLayer).collider;

        if (!_enemy.RayCheckerCompo.WhatRayCatch(Vector2.up, 1f, _enemy.WallLayer).collider)
        {
            nextVecList.Add(Vector2.up);
        }
        if (!_enemy.RayCheckerCompo.WhatRayCatch(Vector2.down, 1f, _enemy.WallLayer).collider)
        {
            nextVecList.Add(Vector2.down);
        }
        if (!_enemy.RayCheckerCompo.WhatRayCatch(Vector2.right, 1f, _enemy.WallLayer).collider)
        {
            nextVecList.Add(Vector2.right);
        }
        if (!_enemy.RayCheckerCompo.WhatRayCatch(Vector2.left, 1f, _enemy.WallLayer).collider)
        {
            nextVecList.Add(Vector2.left);
        }

        if (_enemy.RayCheckerCompo.WhatRayCatch(Vector2.up, 1f, _enemy.WallLayer).collider
            && _enemy.RayCheckerCompo.WhatRayCatch(Vector2.down, 1f, _enemy.WallLayer).collider
            && _enemy.RayCheckerCompo.WhatRayCatch(Vector2.right, 1f, _enemy.WallLayer).collider
            && _enemy.RayCheckerCompo.WhatRayCatch(Vector2.left, 1f, _enemy.WallLayer).collider)
        {
            return;
        }
        
        
        _enemy.moveDir = nextVecList[Random.Range(0, nextVecList.Count)];
        
        if (_enemy.IsDead == false)
            _enemy.HandleSpriteFlip(_enemy.moveDir.x);
        
        _enemy.MovementCompo.SetMovement((Vector3)_enemy.moveDir + _enemy.transform.position);
        
    }

    public override void UpdateState()
    {
        base.UpdateState();

        if (!_enemy.IsMoved)
        {
            _stateMachine.ChangeState(EnemyEnum.Idle);
        }
        

        Debug.DrawRay(_enemy.transform.position, _dir * 1f, Color.red);
    }
}