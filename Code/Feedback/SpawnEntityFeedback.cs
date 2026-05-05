using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum childEnemyType
{
    Skul,
    Slime
}
public class SpawnEntityFeedback : Feedback
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private GameObject prefabs;
    [SerializeField] private childEnemyType choise;
    private Transform _parentsTrm;
    public override void PlayFeedback()
    {
        _parentsTrm = enemy.GetComponentInParent<Transform>().gameObject.transform.parent;
        switch (choise)
        {
            case childEnemyType.Skul:
                StartCoroutine(DelayCoroutine());
                break;
            case childEnemyType.Slime:
                Vector3 nextVec = new Vector3(Mathf.Round(transform.position.x), Mathf.Round(transform.position.y));
                if (!enemy.RayCheckerCompo.WhatRayCatch(Vector2.right, 1f, enemy.WallLayer).collider)
                {
                    Instantiate(prefabs,nextVec + Vector3.right , Quaternion.identity, _parentsTrm);
                }
                if (!enemy.RayCheckerCompo.WhatRayCatch(Vector2.left, 1f, enemy.WallLayer).collider)
                {
                    Instantiate(prefabs,nextVec + Vector3.left , Quaternion.identity, _parentsTrm);
                }
                break;
        }
    }

    IEnumerator DelayCoroutine()
    {
        yield return new WaitForSeconds(1.4f);
        if (!enemy.RayCheckerCompo.WhatRayCatch(Vector2.up, 1f, enemy.WallLayer).collider)
        {
            Instantiate(prefabs,enemy.transform.position + Vector3.up, Quaternion.identity, _parentsTrm);
        }
        if (!enemy.RayCheckerCompo.WhatRayCatch(Vector2.down, 1f, enemy.WallLayer).collider)
        {
            Instantiate(prefabs,enemy.transform.position + Vector3.down , Quaternion.identity, _parentsTrm);
        }
        if (!enemy.RayCheckerCompo.WhatRayCatch(Vector2.right, 1f, enemy.WallLayer).collider)
        {
            Instantiate(prefabs,enemy.transform.position + Vector3.right , Quaternion.identity, _parentsTrm);
        }
        if (!enemy.RayCheckerCompo.WhatRayCatch(Vector2.left, 1f, enemy.WallLayer).collider)
        {
            Instantiate(prefabs,enemy.transform.position + Vector3.left , Quaternion.identity, _parentsTrm);
        }
    }

    public override void StopFeedback()
    {
        
    }
}
