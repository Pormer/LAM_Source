using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NecromancerEnemy : Enemy
{
    public EnemyStateMachine StateMachine;
    protected override void Awake()
    {
        base.Awake();
        StateMachine = new EnemyStateMachine();

        StateMachine.AddState(EnemyEnum.Idle, new NecromancerIdleState(this, StateMachine, "Idle"));
        StateMachine.AddState(EnemyEnum.Move, new NecromancerMoveState(this, StateMachine, "Move"));
        StateMachine.AddState(EnemyEnum.Dead, new NecromancerDeadState(this, StateMachine, "Dead"));
        StateMachine.AddState(EnemyEnum.Hit, new NecromancerHitState(this, StateMachine, "Hit"));
        StateMachine.AddState(EnemyEnum.Attack, new NecromancerAttackState(this, StateMachine, "Attack"));

        //시작 했을때 상태
        StateMachine.Initalize(EnemyEnum.Idle, this);
    }

    public override void SetDeadState()
    {
        StateMachine.ChangeState(EnemyEnum.Dead);
    }
    
    public void SetHitState()
    {
        StateMachine.ChangeState(EnemyEnum.Hit);
    }

    private void Update()
    {
        StateMachine.CurrentsState.UpdateState();
    }

    public override void AnimationEndTrigger()
    {
        StateMachine.CurrentsState.AnimationEndTrigger();
    }
    
    public void ResetItem()
    {
        CanStateChangeable = true;
        IsDead = false;
        targetTrm = null;
        HealthCompo.ResetHealth();
        StateMachine.ChangeState(EnemyEnum.Idle);
        gameObject.layer = EnemyLayer;
    }
}
