using UnityEngine;

public class AgentRayChecker : MonoBehaviour
{
    public ContactFilter2D filter;
    public int detectCount = 1;

    private Collider2D[] _colliders;
    private Vector2 _dir;
    private float _distance;

    private Vector3 _tranVec;
    
    private void Awake()
    {
        _colliders = new Collider2D[detectCount];
    }
    
    public RaycastHit2D WhatRayCatch(Vector2 dir, float distance, int layerM)
    {
        RaycastHit2D rayHit = Physics2D.Raycast(
            transform.position, dir, distance, layerM);
        return rayHit;
    }
    
    public bool WhatCircleRayCatch(Vector2 dir, float distance)
    {
        _dir = dir;
        _distance = distance;
        
        int cnt = Physics2D.OverlapCircle(_tranVec + (Vector3)dir, distance, filter, _colliders);
        
        return cnt > 0;
    }

    private void Update()
    {
        _tranVec = new Vector3(transform.position.x, transform.position.y - 0.24f, 0);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(_tranVec + (Vector3)_dir, _distance);
        Gizmos.color = Color.white;
    }
#endif
}
