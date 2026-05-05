using UnityEngine;

public class AnimationFeedback : Feedback
{
    [SerializeField] private Player player;
    [SerializeField] private Animator anim;
    private readonly int _hitHash = Animator.StringToHash("Hit");

    public override void PlayFeedback()
    {
        anim.SetBool(_hitHash, true);
    }

    public override void StopFeedback()
    {
        anim.SetBool(_hitHash, false);
    }
}
