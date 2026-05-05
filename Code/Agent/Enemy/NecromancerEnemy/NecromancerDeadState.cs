using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NecromancerDeadState : EnemyState
{
    private readonly int _deadLayer = LayerMask.NameToLayer("DeadBody");
    private bool _onExplosion = false;
    
    public NecromancerDeadState(Enemy enemy, EnemyStateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        _enemy.gameObject.layer = _deadLayer;
        _enemy.MovementCompo.StopImmediately();
        _enemy.SetDead(true);
        _onExplosion = false;
    }

    public override void UpdateState()
    {
        base.UpdateState();

        if (_endTriggerCalled && !_onExplosion)
        {
            _onExplosion = true;
            PlayExplosion();
        }
    }

    private void PlayExplosion()
    {
        _enemy.FinalDeadEvent?.Invoke();
        _enemy.gameObject.SetActive(false);
    }
}
