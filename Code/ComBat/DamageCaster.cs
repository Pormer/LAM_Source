using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageCaster : MonoBehaviour
{
    public ContactFilter2D filter;
    public float dammgeRadius;
    public int detectCount = 1;

    private Collider2D[] _colliders;

    private Vector2 _dir;

    private void Awake()
    {
        _colliders = new Collider2D[detectCount];
    }

    public bool CastDamage(Vector2 dir ,int damage, float knockbackPower)
    {
        _dir = dir;
        int cnt = Physics2D.OverlapCircle(transform.position + (Vector3)dir, dammgeRadius, filter, _colliders);
        
        for (int i = 0; i < cnt; i++)
        {
            if (_colliders[i].TryGetComponent(out Health health))
            {
                Vector2 direction = _colliders[i].transform.position - transform.position;

                RaycastHit2D hit = Physics2D.Raycast(transform.position + (Vector3)dir, direction.normalized, direction.magnitude,
                    filter.layerMask);

                health.TakeDamage(damage, hit.normal, hit.point, knockbackPower);
                /*if (_colliders[i].TryGetComponent(out Agent agent))
                {
                    if(!agent.IsMoved) health.TakeDamage(damage, hit.normal, hit.point, knockbackPower);
                }*/
            }
        }
        return cnt > 0;
    }

    public bool CastDamage(Vector2 dir, int damage)
    {
        _dir = dir;
        int cnt = Physics2D.OverlapCircle(transform.position + (Vector3)dir, dammgeRadius, filter, _colliders);
        for (int i = 0; i < cnt; i++)
        {
            if (_colliders[i].TryGetComponent(out Health health))
            {
                Vector2 direction = _colliders[i].transform.position - transform.position;

                RaycastHit2D hit = Physics2D.Raycast(transform.position + (Vector3)dir, direction.normalized,
                    direction.magnitude,
                    filter.layerMask);

                health.TakeDamage(damage, hit.normal, hit.point, 0);
            }
        }
        return cnt > 0;
    }

    public bool CatchIsPlayer(Vector2 dir)
    {
        _dir = dir;
        int cnt = Physics2D.OverlapCircle(transform.position + (Vector3)dir, dammgeRadius, filter, _colliders);
        
        return cnt > 0;
    }
    
    #if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position + (Vector3)_dir, dammgeRadius);
        Gizmos.color = Color.white;
    }
    #endif
}
