using UnityEngine;
using UnityEngine.Serialization;

public class AgentAnimationTrigger : MonoBehaviour
{
    [SerializeField] private Enemy enemy;

    private void AnimationEndTrigger()
    {
        enemy.AnimationEndTrigger();
    }
    private void AnimationAttackTrigger()
    {
        enemy.Attack();
    }
}