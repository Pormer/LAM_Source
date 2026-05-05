using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spike : MonoBehaviour
{
    private DamageCaster _damageCastCompo;
    private Animator _anim;

    [SerializeField] private float maxAttackDelay;
    private float _curAttackDelay;
    private bool _isAttack;
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    private void Awake()
    {
        _damageCastCompo = transform.Find("DamageCaster").GetComponent<DamageCaster>();
        _anim = transform.Find("Visual").GetComponent<Animator>();
    }

    public void Attack()
    {
        _isAttack = true;
    }

    public void AnimationEndTrigger()
    {
        _isAttack = false;
        _anim.SetBool(AttackHash, false);
    }
    
    private void Update()
    {
        _curAttackDelay += Time.deltaTime;

        if (maxAttackDelay < _curAttackDelay)
        {
            _anim.SetBool(AttackHash, true);
            _curAttackDelay = 0;
        }

        if ( _isAttack && _damageCastCompo.CastDamage(Vector2.zero, 1))
        {
            _isAttack = false;
        }
    }
}