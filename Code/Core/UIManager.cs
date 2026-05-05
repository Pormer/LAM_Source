using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoSingleton<UIManager>
{
    [Header("___Floor___")]
    [SerializeField] private LevelManager levelM;
    [SerializeField] private TextMeshProUGUI currentFloorTxt;
    
    [Header("___Health___")]
    public GameObject[] healthObjs;
    private GameObject _curHealth;
    public int PrevHealth { get; set; } = 5;

    [Header("___Quest___")] 
    [SerializeField] private Image[] questImageObj;
    private TextMeshProUGUI _questTxt;
    private int _isCheckHash = Shader.PropertyToID("_IsCheck");
    private Material _targetMat;

    [Header("___GameOver___")] 
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject gameClearPanel;

    [Header("___Tutorial___")] 
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private TextMeshProUGUI tooltipTxt;

    private void Start()
    {
        
        GameManager.Instance.healthPoint.Value = GameManager.Instance.Player.HealthCompo.CurrentHealth;
        GameManager.Instance.healthPoint.OnValueChanged += HandleChangeHealthObj;
        levelM.OnCurrentFloorChange += HandleChangeFloor;
        levelM.OnClearGame += () => gameClearPanel.SetActive(true);
        if (levelM.IsEndTutorial)
        {
            StartCoroutine(Delay());
            return;
        }
        HandleChangeFloor();
    }

    private IEnumerator Delay()
    {
        yield return new WaitUntil(() => levelM.CurrentFloor >= 13);
        HandleChangeFloor();
    }

    public void HandleChangeFloor()
    {
        //최대층에서 현재층 뺀걸로 보이기(최대층 안정함)
        string floorMessage = $"{levelM.CurrentFloor + 1 - levelM.tutorialCount}층";
        if (levelM.MaxFloor+1 <= levelM.CurrentFloor)
        {
            floorMessage = "GameClear";
        }
        else if(!(levelM.CurrentFloor >= levelM.tutorialCount))
        {
            floorMessage = "Tutorial";
        }
        currentFloorTxt.text = floorMessage;
        //마지막 층이면 게임 클리어 메시지로 변경
    }

    public void HandleChangeQuest(LevelMode mode)
    {
        LevelMode choise = mode;
        
        switch (choise)
        {
            case LevelMode.KeyMode:
                questImageObj[(int)choise].gameObject.SetActive(true);
                _targetMat = questImageObj[(int)choise].material;

                break;
            case LevelMode.MonsterMode:
                questImageObj[(int)choise].gameObject.SetActive(true);
                _targetMat = questImageObj[(int)choise].material;

                _questTxt = questImageObj[(int)choise].transform.Find("TextMessage").GetComponent<TextMeshProUGUI>();
                break;
            case LevelMode.CoinMode:
                questImageObj[(int)choise].gameObject.SetActive(true);
                _targetMat = questImageObj[(int)choise].material;

                _questTxt = questImageObj[(int)choise].transform.Find("TextMessage").GetComponent<TextMeshProUGUI>();
                break;
            default:
                questImageObj[0].gameObject.SetActive(false); 
                questImageObj[1].gameObject.SetActive(false); 
                questImageObj[2].gameObject.SetActive(false); 
                break;
        }

        foreach (Image item in questImageObj)
        {
            if((int)choise > 2) break; 
            if (questImageObj[(int)choise] != item)
            {
                item.gameObject.SetActive(false);
            }
        }
    }

    public void HandleOnQuestImageLight(bool active)
    {
        if (active)
        {
            _targetMat?.SetInt(_isCheckHash, 1);
        }
        else
        {
            _targetMat?.SetInt(_isCheckHash, 0);
        }
    }

    public void HandleChageUIQuestCount(int count, int max /*LevelMode mode*/)
    {
        _questTxt.text = $"{count} / {max}";
    }

    private void HandleChangeHealthObj(int prev, int next)
    {
        if (prev < next)
        {
            healthObjs[prev].SetActive(true);
        }
        else if(prev > next)
        {
            healthObjs[next].SetActive(false);
        }
    }

    public void GameOverPanelActive()
    {
        gameOverPanel.SetActive(true);
        TextMeshProUGUI curFloormessage = gameOverPanel.transform.Find("CurFloorTxt").GetComponent<TextMeshProUGUI>();
        curFloormessage.text = $"{levelM.CurrentFloor + 1 - levelM.tutorialCount}층";   
    }

    public void LobbySceneLoad()
    {
        AudioManager.Instance.PlaySfx(Sfx.Btn);

        AudioManager.Instance.PlaySfx(Sfx.screen);
        AudioManager.Instance.PlayBgm(true, 0);

        SceneManager.LoadScene(sceneName: "Lobby");
    }

    public void Tutorial(string tip)
    {
        tutorialPanel.SetActive(true);
        tooltipTxt.text = tip;
        Time.timeScale = 0;
    }

    public void TutoClick()
    {
        Time.timeScale = 1;
    }
}
