using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStateMachine
{
    public EnemyState CurrentsState { get; private set; }
    public Dictionary<EnemyEnum, EnemyState> StateDictionary = new Dictionary<EnemyEnum, EnemyState>();

    public Enemy _enemy;

    public void Initalize(EnemyEnum startState, Enemy enemy)
    {
        _enemy = enemy;
        CurrentsState = StateDictionary[startState];
        CurrentsState.Enter();
    }

    public void ChangeState(EnemyEnum newState, bool forceMode = false)
    {
        if(_enemy.CanStateChangeable == false && forceMode == false) return;
        if(_enemy.IsDead) return;
        
        CurrentsState.Exit();
        CurrentsState = StateDictionary[newState];
        CurrentsState.Enter();
    }

    public void AddState(EnemyEnum stateEnum, EnemyState enemyState)
    {
        StateDictionary.Add(stateEnum, enemyState);
    }
}