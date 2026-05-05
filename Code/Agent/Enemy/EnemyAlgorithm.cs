using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyAlgorithm : MonoBehaviour
{
    private Astar followPathAl;
    private bool _isAttack;

    private int _count;

    private void Awake()
    {
        followPathAl = GetComponent<Astar>();
    }


    public Vector2 DefaultState()
    {
        int xPos = Random.Range(-1, 2);
        int yPos = Random.Range(-1, 2);

        if (xPos == 0 || yPos == 0)
        {
            if (Mathf.Abs(xPos) + Mathf.Abs(yPos) != 0)
            {
                return new Vector2(xPos, yPos);
            }
        }

        return DefaultState();
    }

    public Vector2 FollowState(Vector2 target)
    {
        Vector2 followPos = (Vector3)target - transform.position;
        int moveNum = 0;

        if (Mathf.Abs(followPos.x) > Mathf.Abs(followPos.y))
        {
            moveNum = (int)Mathf.Sign(followPos.x);
            return new Vector2(moveNum, 0);
        }
        else
        {
            moveNum = (int)Mathf.Sign(followPos.y);
            return new Vector2(0, moveNum);
        }
    }

    public Vector2 FollowAsState(Transform first, Transform target, int wallLayer)
    {
        Vector2Int originVec = followPathAl.FindPath(first.position, target.position, wallLayer);
        
        Vector2 nextVec = FollowState(originVec);
        return nextVec;
    }
    
}