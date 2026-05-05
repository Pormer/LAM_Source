using UnityEngine;

public class NecromancerIdleState : EnemyState
{
    private bool _isAttackOver;

    public NecromancerIdleState(Enemy enemy, EnemyStateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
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
        _enemy.moveDir = _enemy.EnemyAl.DefaultState();


        if (_enemy.targetTrm && !_enemy.IsAttackMode)
        {
            _enemy.IsAttackMode = true;
            _stateMachine.ChangeState(EnemyEnum.Attack);
            return;
        }

        if (_enemy.IsDead == false)
            _enemy.HandleSpriteFlip(_enemy.moveDir.x);

        _stateMachine.ChangeState(EnemyEnum.Move);
    }

    public override void UpdateState()
    {
        base.UpdateState();

        Collider2D player = _enemy.GetPlayerInRange();

        if (player != null && _enemy.targetTrm == null)
        {
            _enemy.targetTrm = player.transform;
        }
    }

    public override void Exit()
    {
        base.Exit();
        GameManager.Instance.OnMoveEvent -= HandleChangeMove;
    }
}