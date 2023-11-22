using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAtk : EnemyState
{
    public override void OnEnter(BaseEnemy enemy)
    {
        base.OnEnter(enemy);
        // Start animation
        /*if (skeletonAnimation != null)
        {
            var animState = skeletonAnimation.AnimationState;
            animState.AddAnimation(0, "Attack", false, 0);
        }*/
        if (animator != null)
        {
            animator.SetBool("attack", true);
        }
    }
    public override void OnExit()
    {
        if(!enemyController._pathData.isLoop) _enemy.transform.DOKill();
        if (animator != null)
        {
            animator.SetBool("attack", false);
        }
    }

    public override void UpdateState()
    {
        base.UpdateState();
        state = EnemyStates.Atk;
    }
}
