using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class ItemAnimationTrigger : MonoBehaviour
{
    [SerializeField] private Spike item;

    private void AnimationEndTrigger()
    {
        item.AnimationEndTrigger();
    }
    private void AnimationAttackTrigger()
    {
        item.Attack();
    }
}
