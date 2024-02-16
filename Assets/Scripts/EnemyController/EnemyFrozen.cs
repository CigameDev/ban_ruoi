using BehaviorDesigner.Runtime;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFrozen : EnemyState
{
    public BehaviorTree bhTree;

    public BossController bossController;

    public override void OnEnter(BaseEnemy enemy)
    {
        base.OnEnter(enemy);
        enemy.transform.DOKill();
        if (animator != null)
        {
            animator.speed = 0;
        }
        LazyLoadBHTree(enemy);
        LazyLoadBossController(enemy);
        if (skeletonAnimation)
        {
            var animState = skeletonAnimation.AnimationState;
            animState.AddEmptyAnimation(0, 0, 0);
        }

        if (bhTree != null)
        {
            //bhTree.DisableBehavior(true);
            var isFrozenBT = bhTree.GetVariable("isFrozen");
            if (isFrozenBT != null)
            {
                isFrozenBT.SetValue(true);
            }
        }

        if (bossController != null)
        {
            bossController.StopAim();
            bossController.StopShootCoroutine();
        }
    }

    private void LazyLoadBossController(BaseEnemy enemy)
    {
        if (bossController == null)
        {
            bossController = enemy.GetComponent<BossController>();
        }
    }

    private void LazyLoadBHTree(BaseEnemy enemy)
    {
        if (bhTree == null)
        {
            bhTree = enemy.GetComponent<BehaviorTree>();
        }
    }

    public override void OnExit()
    {
        if (animator != null)
        {
            animator.speed = 1;
        }

        if (bhTree != null)
        {
            //bhTree.EnableBehavior();
            bhTree.Start();
            var isFrozenBT = bhTree.GetVariable("isFrozen");
            if(isFrozenBT != null)
            {
                isFrozenBT.SetValue(false);
            }
        }
    }

    public override void UpdateState()
    {
        base.UpdateState();
        state = EnemyStates.Frozen;
    }
}
