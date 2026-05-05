using UnityEngine;
using DG.Tweening;

public class AgentMovement : MonoBehaviour
{
    public Agent Owner { get; protected set; }

    public Rigidbody2D Rigid { get; protected set; }
    public AgentRayChecker RayChecker { get; protected set; }

    private bool _isMove;
    private LayerMask _wallLayer;
    
    public Tween MoveTween { get; private set; }
    
    public void Initalize(Agent agent)
    {
        Owner = agent;
        Rigid = GetComponent<Rigidbody2D>();
        RayChecker = GetComponent<AgentRayChecker>();
        _wallLayer = LayerMask.GetMask("Wall");
    }
    
    public void SetMovement(Vector2 movePos)
    {
        if(Owner.IsMoved) return;
        
        Owner.IsMoved = true;
        MoveTween = transform.DOMove(movePos, 0.25f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            Owner.IsMoved = false;
            
        });
    }
    
    public void StopImmediately()
    {
        Rigid.velocity = Vector2.zero;
        MoveTween?.Kill();
        Owner.IsMoved = false;
    }

    public void GetKnockback(Vector2 direction)
    {
        //if(Owner.IsMoved) return;
        if (TryGetComponent(out Player player))
        {
            if(player.IsMoved) return;
        }
        
        StopImmediately();
        
        Vector3 nextVec = new Vector3(Mathf.Round(transform.position.x), Mathf.Round(transform.position.y));
        Vector3 differnce = (Vector3)direction + nextVec;
        
        if(RayChecker.WhatRayCatch(direction, 0.8f, _wallLayer).collider) return;
        
        Owner.IsMoved = true;
        MoveTween = transform.DOMove(differnce, 0.2f).SetEase(Ease.OutExpo).OnComplete(() =>
        {
            Owner.IsMoved = false;
        });
    }
}
