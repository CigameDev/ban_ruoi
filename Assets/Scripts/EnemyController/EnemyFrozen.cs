using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFrozen : EnemyState
{
    public override void OnEnter(BaseEnemy enemy)
    {
        base.OnEnter(enemy);
        
        if (animator != null)
        {
            animator.speed = 0;
        }
    }
    public override void OnExit()
    {
        if (animator != null)
        {
            animator.speed = 1;
        }
    }

    public override void UpdateState()
    {
        base.UpdateState();
        state = EnemyStates.Frozen;
    }
}
