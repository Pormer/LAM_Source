using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GetKeyFeedback : Feedback
{
    public override void PlayFeedback()
    {
        GameManager.Instance.HandleOnOpenDoor();
    }

    public override void StopFeedback()
    {
        
    }
}
