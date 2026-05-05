using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class MoveTimerManager : MonoBehaviour
{
    [SerializeField] private float maxTime;
    private float _currentTime;

    private void Update()
    {
        _currentTime += Time.deltaTime;
        
        if (maxTime < _currentTime)
        {
            GameManager.Instance.HandleOnMove();
            _currentTime = 0;
        }
    }
}
