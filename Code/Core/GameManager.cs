using System;
using UnityEngine;
using UnityEngine.Serialization;

public class GameManager : MonoSingleton<GameManager>
{
    public event Action OnMoveEvent;
    public event Action OnEnemyEvent;

    public event Action OnOpenDoorEvent;
    
    [field: SerializeField] public Agent Player { get; private set; }


    public NotifyValue<int> coinPoint;
    public NotifyValue<int> healthPoint;

    public bool IsGameOver { get; private set; }

    private void Update()
    {
        healthPoint.Value = Player.HealthCompo.CurrentHealth;
    }

    public void HandleOnMove()
    {
        OnMoveEvent?.Invoke();
    }
    public void HandleOnEnemyMove()
    {
        OnEnemyEvent?.Invoke();
    }

    public void HandleOnOpenDoor()
    {
        OnOpenDoorEvent?.Invoke();
    }

    public void GameClear()
    {
        IsGameOver = true;
        Time.timeScale = 0;
    }

    public void GameOver()
    {
        IsGameOver = true;
        UIManager.Instance.GameOverPanelActive();
        Time.timeScale = 0;
    }
}
