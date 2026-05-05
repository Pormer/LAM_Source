using Cinemachine;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playTxt;
    [SerializeField] private CinemachineVirtualCamera virCam;
    [SerializeField] private GameObject settingUI;

    private void Awake()
    {
        Time.timeScale = 1;
    }

    private void Start()
    {
        if(SceneManager.GetActiveScene().name == "Lobby") AudioManager.Instance.PlayBgm(true, 0);
    }

    public void GameStart()
    {
        AudioManager.Instance.PlaySfx(Sfx.Btn);
        SceneManager.LoadScene(sceneName: "InGame");
        AudioManager.Instance.PlaySfx(Sfx.screen);
        AudioManager.Instance.PlayBgm(true, 1);
    }

    public void GameSetting()
    {
        AudioManager.Instance.PlaySfx(Sfx.Btn);
        virCam.Priority *= -1;
    }

    public void ExitGame()
    {
        AudioManager.Instance.PlaySfx(Sfx.Btn);
        Application.Quit();
    }

    public void RoadGame()
    {
        Time.timeScale = 1;
    }

    public void DataClean()
    {
        PlayerPrefs.SetInt("CurrentFloor", 0);
        PlayerPrefs.SetInt("Tutorial", 0);
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name != "Lobby")
        {
            if (Input.GetButtonDown("Cancel") && !GameManager.Instance.IsGameOver)
            {
                settingUI.SetActive(true);
                Time.timeScale = 0;
            }
        }
    }
}