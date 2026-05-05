using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemCatch : MonoBehaviour
{
    public ContactFilter2D filter;
    [SerializeField] private float _distance;
    [SerializeField] private int castCount;
    private Collider2D[] _colliders;

    private void Awake()
    {
        _colliders = new Collider2D[castCount];
    }

    private void LateUpdate()
    {
        int cnt = Physics2D.OverlapCircle(new Vector2(transform.position.x, transform.position.y - 0.24f), _distance, filter, _colliders);

        if (cnt > 0)
        {
            for (int i = 0; i < cnt; i++)
            {
                if(_colliders[i].TryGetComponent(out Item item))
                {
                    item.OnTrigger?.Invoke();
                }
                _colliders[i].gameObject.SetActive(false);
            }
        }
    }
#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(new Vector2(transform.position.x, transform.position.y - 0.24f), _distance);
    }
#endif
}
