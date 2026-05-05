using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public UnityEvent OnHitEvent;
    public UnityEvent OnDeadEvent;

    private Coroutine _delayCoru;
    private bool _isDelay;

    [field: SerializeField] public int MaxHealth { get; private set; } = 5;

    private int _currentHealth;
    public int CurrentHealth
    {
        get => _currentHealth;
        set
        {
            if(value > MaxHealth || value < 0) return;
            _currentHealth = value;
        }
    }
    private Agent _owner;

    public void Initialize(Agent owner)
    {
        _owner = owner;
        ResetHealth();
    }

    public void ResetHealth()
    {
        CurrentHealth = MaxHealth;
    }

    public void TakeDamage(int amount, Vector2 normal, Vector2 point, float knockbackPower)
    {
        if(_isDelay) return;
        CurrentHealth -= amount;
        OnHitEvent?.Invoke();
        
        if(knockbackPower > 0)
            _owner.MovementCompo.GetKnockback(new Vector2(Mathf.Round(normal.x), Mathf.Round(normal.y)) * -1);

        if (CurrentHealth <= 0)
        {
            OnDeadEvent?.Invoke();
        }

        _delayCoru = StartCoroutine(DelayCoroutine());
    }

    IEnumerator DelayCoroutine()
    {
        _isDelay = true;
        yield return new WaitForSeconds(0.8f);
        _isDelay = false;
    }
}
