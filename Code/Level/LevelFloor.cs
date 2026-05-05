using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

public class LevelFloor : MonoBehaviour
{
    public NotifyValue<int> OnCurEnemyChage;
    [SerializeField] private GameObject levelFloorTileObj;
    [SerializeField] private List<Enemy> levelEnemyList;
    [SerializeField] private Vector3 startPos;

    public int MaxEnemyCount { get; private set; }
    //현재 켜져있는 적 확인 하는 프로퍼티(층의 적을 다 죽여야 넘어갈 수 있는 층에서 사용)
    public int CurEnemyCount
    {
        get
        {
            int curActiveEnemy = 0;
            foreach (Enemy item in levelEnemyList)
            {
                if (item.gameObject.activeSelf) curActiveEnemy++;
            }

            return curActiveEnemy;
        }
    }

    private void Update()
    {
        OnCurEnemyChage.Value = CurEnemyCount;

        if (GameManager.Instance.Player.HealthCompo.CurrentHealth <= 0) OffActive();
        
        Enemy[] enemyArray = GetComponentsInChildren<Enemy>();

        List<Enemy> newEnemyList = enemyArray.ToList();
        levelEnemyList = newEnemyList;
        
        if(MaxEnemyCount < CurEnemyCount) MaxEnemyCount = CurEnemyCount;
    }

    private void OnEnable()
    {
        if (GameManager.Instance.Player.MovementCompo != null)
        {
            GameManager.Instance.Player.MovementCompo.StopImmediately();
        }

        GameManager.Instance.Player.transform.position = startPos;
        levelFloorTileObj.SetActive(true);
        OnActive();
        MaxEnemyCount = CurEnemyCount;
    }

    private void OnDisable()
    {
        levelFloorTileObj.SetActive(false);
        OffActive();
    }

    private void OnActive()
    {
        Enemy[] enemyArray = GetComponentsInChildren<Enemy>();

        List<Enemy> newEnemyList = enemyArray.ToList();
        levelEnemyList = newEnemyList;
        
        foreach (Enemy item in levelEnemyList)
        {
            item.gameObject.SetActive(true);
        }
    }
    
    private void OffActive()
    {
        foreach (Enemy item in levelEnemyList)
        {
            item.gameObject.SetActive(false);
        }
        
        UIManager.Instance.HandleOnQuestImageLight(false);
    }
#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(new Vector3(startPos.x, startPos.y - 0.24f), new Vector3(1,1));
    }
#endif
}
