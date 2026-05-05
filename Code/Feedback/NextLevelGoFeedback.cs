using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NextLevelGoFeedback : Feedback
{

    public override void PlayFeedback()
    {
        GameManager.Instance.coinPoint.Value = 0;

        LevelManager.Instance.GoToNextFloor();
    }

    public override void StopFeedback()
    {
        
    }
}
