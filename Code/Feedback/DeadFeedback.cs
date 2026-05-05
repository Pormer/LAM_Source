using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadFeedback : Feedback
{
    public override void PlayFeedback()
    {
        Time.timeScale = 0;
    }

    public override void StopFeedback()
    {
    }
}
