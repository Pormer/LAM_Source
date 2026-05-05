using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class BlinkFeedback : Feedback
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private SpriteRenderer targetRenderer;

    [SerializeField] private string propertyName;
    //[SerializeField] private float flashTime = 0.1f;

    private Material _targetMat;

    private int _isAngryHash = Shader.PropertyToID("_IsAngry");

    private void Awake()
    {
        _isAngryHash = Shader.PropertyToID(propertyName);
        _targetMat = targetRenderer.material; //스프라이트 랜더러에 있는 매티리얼을 가져온다.
    }

    public override void PlayFeedback()
    {
        _targetMat.SetInt(_isAngryHash, 1);
    }

    /*private IEnumerator DelayBlink()
    {
        yield return new WaitForSeconds(flashTime);
        _targetMat.SetInt(_isAngryHash, 0);
    }*/

    private void Update()
    {
        if (!enemy.IsAttackMode)
        {
            _targetMat.SetInt(_isAngryHash, 0);
        }
    }

    public override void StopFeedback()
    {
        StopAllCoroutines();
        _targetMat.SetInt(_isAngryHash, 0);
    }
}