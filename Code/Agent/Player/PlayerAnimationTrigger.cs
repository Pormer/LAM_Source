using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerAnimationTrigger : MonoBehaviour
{
    private Animator _anim;
    [SerializeField] private Player player;
    
    private readonly int _hitHash = Animator.StringToHash("Hit");
    private readonly int _deadHash = Animator.StringToHash("Dead");


    private void Awake()
    {
        _anim = GetComponent<Animator>();
    }

    public void OnHitTrigger()
    {
        _anim.SetBool(_hitHash, true);
    }
    
    private void OffHitTrigger()
    {
        _anim.SetBool(_hitHash, false);
    }
    
    public void OnDeadTrigger()
    {
        _anim.SetBool(_deadHash, true);
    }
    
    private void OffDeadTrigger()
    {
        player.FinalDeadEvent?.Invoke();
    }
}
