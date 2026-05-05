using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class LevelManager : MonoSingleton<LevelManager>
{
    public event Action OnCurrentFloorChange; //층이 바뀔때 사용할 이벤트
    public event Action OnClearGame; //층이 바뀔때 사용할 이벤트

    private int _currentFloorNum;

    public int MaxFloor { get; private set; }

    public int CurrentFloor
    {
        get => _currentFloorNum;

        set
        {
            _currentFloorNum = value;
            
            if (_currentFloorNum >= floorList.Count)
            {
                //게임 클리어 이벤트
                AudioManager.Instance.PlaySfx(Sfx.Clear);
                AudioManager.Instance.PlayBgm(false, 1);
                OnClearGame?.Invoke();
                GameManager.Instance.GameClear();
                return;
            }
            OnCurrentFloorChange?.Invoke();
            curFloorObj.gameObject.SetActive(false);
            curFloorObj = floorList[_currentFloorNum];
            curFloorObj.gameObject.SetActive(true);
        }
    }

    public int tutorialCount;

    public List<LevelFloor> floorList;
    
    private LevelFloor curFloorObj;
    public bool IsTutorial { get; set; }
    public bool IsEndTutorial { get; set; }


    private void Awake()
    { 
        MaxFloor = floorList.Count-1;
        IsTutorial = true;
        int num = PlayerPrefs.GetInt("Tutorial", 0);
        IsEndTutorial = num != 0;
    }

    private void Start()
    {
        foreach (var item in floorList)
        {
            item.gameObject.SetActive(false);
        }
        _currentFloorNum = IsEndTutorial ? tutorialCount : 0;
        curFloorObj = floorList[CurrentFloor];
        curFloorObj.gameObject.SetActive(true);
    }

    //이 함수 가저가서 다음 층으로 올라갈때 실행
    public void GoToNextFloor()
    {
        CurrentFloor++;
    }

    //개발자 스테이지 스킵
    /*private void Update()
    {
        if (Input.GetButtonDown("Jump"))
        {
            GoToNextFloor();
        }
    }*/
}
