using DG.Tweening;
using UnityEngine;

public enum LevelMode
{
    KeyMode,
    MonsterMode,
    CoinMode,
    None
}

public class OpenNextLevel : MonoBehaviour
{
    public LevelMode choiceMode;
    [SerializeField] private Vector3 stairPos;
    
    [SerializeField] private int wantCoinCount;

    [SerializeField] private GameObject stairObj;
    private LevelFloor _level;
    private int _maxMonsterCount;
    private Vector3 _realStairPos;
    private void OnEnable()
    {
        UIManager.Instance.HandleChangeQuest(choiceMode);
        _realStairPos = new Vector3(stairPos.x, stairPos.y - 0.24f);
        switch (choiceMode)
        {
            case LevelMode.None:
                OpenDoor();
                break;
            case LevelMode.KeyMode:
                GameManager.Instance.OnOpenDoorEvent += HandleGetKey;
                break;
            case LevelMode.MonsterMode:
                _level = GetComponent<LevelFloor>();
                _level.OnCurEnemyChage.OnValueChanged += HandleOnMonsterChange;
                UIManager.Instance.HandleChageUIQuestCount(0, _maxMonsterCount);
                break;
            case LevelMode.CoinMode:
                GameManager.Instance.coinPoint.OnValueChanged += HandleOnCoinChange;
                UIManager.Instance.HandleChageUIQuestCount(0, wantCoinCount); 
                break;
        }


    }
    
    void OpenDoor()
    {
        stairObj.transform.position = new Vector3(stairPos.x, stairPos.y + 10f);
        stairObj.transform.DOMove(_realStairPos, 1).SetEase(Ease.InCubic).OnComplete(() =>
        {
            stairObj.layer = LayerMask.NameToLayer("Item");
            AudioManager.Instance.PlaySfx(Sfx.bomb);
            ParticleSystem effect = stairObj.transform.Find("DustEffect").GetComponent<ParticleSystem>();
            effect.Play();
        });
    }

    private void HandleGetKey()
    {
        UIManager.Instance.HandleOnQuestImageLight(true);
        OpenDoor();
    }
    private void HandleOnCoinChange(int prev, int next)
    {
        UIManager.Instance.HandleChageUIQuestCount(next, wantCoinCount);
        
        if (wantCoinCount <= next)
        {
            UIManager.Instance.HandleOnQuestImageLight(true);
            OpenDoor();
        }
    }

    private void HandleOnMonsterChange(int prev, int next)
    {
        UIManager.Instance.HandleChageUIQuestCount(_level.MaxEnemyCount - next, _level.MaxEnemyCount);

        if (next <= 0)
        {
            UIManager.Instance.HandleOnQuestImageLight(true);
            OpenDoor();
        }
    }
#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(new Vector3(stairPos.x, stairPos.y - 0.24f), new Vector3(1,1));
    }
#endif
}