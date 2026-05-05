using UnityEngine;

public class Tutorial : MonoBehaviour
{
    [SerializeField] private TutorialStringSO tooltipSo;

    private int _maxToolTipNum;
    private int _nextToolTipNum;

    private void Awake()
    {
        _maxToolTipNum = tooltipSo.resource.Count;
        LevelManager.Instance.OnCurrentFloorChange += StartNextToolTip;
        if (PlayerPrefs.GetInt("Tutorial", 0) == 0)
        {
            StartNextToolTip();
        }
        else
        {        
            LevelManager.Instance.OnCurrentFloorChange -= StartNextToolTip;
        }
    }

    public void StartNextToolTip()
    {

        if (_maxToolTipNum <= _nextToolTipNum)
        {
            LevelManager.Instance.OnCurrentFloorChange -= StartNextToolTip;
            //LevelManager.Instance.CurrentFloor = 0;
            LevelManager.Instance.IsTutorial = false;
            PlayerPrefs.SetInt("Tutorial", 1);
            gameObject.SetActive(false);
            return;
        }
        UIManager.Instance.Tutorial(tooltipSo.resource[_nextToolTipNum++]);
    }
}
