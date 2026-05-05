using UnityEngine;

public class EnemyIdleState : EnemyState
{
    private Collider2D player;
    private Collider2D _differentEnemy;
    private bool _isAttackTime;

    public EnemyIdleState(Enemy enemy, EnemyStateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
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
        _isAttackTime = false;
        
        if (_enemy.targetTrm != null)
        {
            if (Mathf.Approximately(_enemy.transform.position.x, _enemy.targetTrm.position.x) &&
                Mathf.Approximately(_enemy.transform.position.y, _enemy.targetTrm.position.y))
            {
                _stateMachine.ChangeState(EnemyEnum.Move);
                return;
            }
        }
        
        if (_differentEnemy != null)
        {
            if (Mathf.Approximately(_enemy.transform.position.x, _differentEnemy.transform.position.x) &&
                Mathf.Approximately(_enemy.transform.position.y, _differentEnemy.transform.position.y))
            {
                //Debug.Log($"{_enemy.gameObject.name}");
                _stateMachine.ChangeState(EnemyEnum.Move);
                return;
            }
        }
        
        if (_enemy.RayCheckerCompo.WhatCircleRayCatch(Vector2.zero, 0.86f))
        {
            return;
        }
        
        _stateMachine.ChangeState(player ? EnemyEnum.Chase : EnemyEnum.Move);
    }

    public override void UpdateState()
    {
        base.UpdateState();

         player = _enemy.GetPlayerInRange();
        _differentEnemy = _enemy.GetEnemyInRange();

        
        if (player != null && _enemy.targetTrm == null)
        {
            _enemy.targetTrm = player.transform;
        }
        /*else if(player == null && _enemy.targetTrm != null)
        {
            _enemy.targetTrm = null;
        }*/
        
        if (!_enemy.IsAttackMode) return;
        if(_isAttackTime) return;
        if (_enemy.RayCheckerCompo.WhatCircleRayCatch(Vector2.zero, 0.86f))
        {
            _isAttackTime = true;
            _stateMachine.ChangeState(EnemyEnum.Attack);
            return;
        }
    }

    public override void Exit()
    {
        base.Exit();
        GameManager.Instance.OnMoveEvent -= HandleChangeMove;
    }
}