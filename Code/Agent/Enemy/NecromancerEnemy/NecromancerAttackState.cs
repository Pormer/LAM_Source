using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NecromancerAttackState : EnemyState
{
    private bool _onExplosion = false;
    
    public NecromancerAttackState(Enemy enemy, EnemyStateMachine stateMachine, string animBoolName) : base(enemy, stateMachine, animBoolName)
    {
    }
    
    public override void Enter()
    {
        base.Enter();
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
        _stateMachine.ChangeState(EnemyEnum.Idle);
    }
}
