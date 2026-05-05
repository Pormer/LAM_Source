using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BgmOutFeedback : Feedback
{
    [SerializeField] private int getBgmNum;
    public override void PlayFeedback()
    {
        AudioManager.Instance.PlayBgm(false, getBgmNum);
    }

    public override void StopFeedback()
    {
        
    }
}
