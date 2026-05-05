using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioFeedback : Feedback
{
    [SerializeField] private Sfx sfx;
    public override void PlayFeedback()
    {
        AudioManager.Instance.PlaySfx(sfx);
    }

    public override void StopFeedback()
    {
        
    }
}
