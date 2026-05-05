using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddHealthPointFeedback : Feedback
{
    
    public override void PlayFeedback()
    {
        GameManager.Instance.Player.HealthCompo.CurrentHealth++;
    }

    public override void StopFeedback()
    {
        
    }
}
