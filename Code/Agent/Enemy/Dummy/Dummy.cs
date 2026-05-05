using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dummy : Enemy
{
    public EnemyStateMachine StateMachine;
    protected override void Awake()
    {
        base.Awake();
        StateMachine = new EnemyStateMachine();
        
        StateMachine.AddState(EnemyEnum.Spawn, new EnemySpawnState(this, StateMachine, "Spawn"));
        StateMachine.AddState(EnemyEnum.Idle, new DummyIdleState(this, StateMachine, "Idle"));
        StateMachine.AddState(EnemyEnum.Dead, new EnemyDeadState(this, StateMachine, "Dead"));
        StateMachine.AddState(EnemyEnum.Hit, new EnemyHitState(this, StateMachine, "Hit"));
        StateMachine.AddState(EnemyEnum.Attack, new EnemyAttackState(this, StateMachine, "Idle"));

        //시작 했을때 상태
        StateMachine.Initalize(EnemyEnum.Spawn, this);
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
