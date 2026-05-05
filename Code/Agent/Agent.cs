using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Agent : MonoBehaviour
{
    /*[Header("Setting")]
    [SerializeField] private float _extraGravity = 30f, _gravityDelay = 0.15f;*/

    #region Comp

    public AgentMovement MovementCompo { get; protected set; }
    public AgentRayChecker RayCheckerCompo { get; protected set; }
    public Animator AnimatorCompo { get; protected set; }
    public DamageCaster DamageCasterCompo { get; protected set; }
    public Health HealthCompo { get; protected set; }
    
    #endregion

    public bool IsMoved { get; set; }
    public bool IsDead { get; protected set; }

    protected float _timeInAir;

    protected virtual void Awake()
    {
        MovementCompo = GetComponent<AgentMovement>();
        MovementCompo.Initalize(this);
        AnimatorCompo = transform.Find("Visual").GetComponent<Animator>();
        
        RayCheckerCompo = GetComponent<AgentRayChecker>();

        HealthCompo = GetComponent<Health>();
        HealthCompo.Initialize(this);
    }

    public virtual void SetDeadState()
    {
        
    }

    #region Flip Character

    public void HandleSpriteFlip(float xDir)
    {
        if (xDir + transform.position.x < transform.position.x)
        {
            transform.eulerAngles = new Vector3(0, -180f, 0);
        }
        else if(xDir + transform.position.x > transform.position.x) 
        {
            transform.eulerAngles = Vector3.zero;
        }
    }
    
    #endregion
}