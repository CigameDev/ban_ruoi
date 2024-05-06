using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyIdle : EnemyState
{
    public override void OnEnter(BaseEnemy enemy)
    {
        base.OnEnter(enemy);
        _enemy.transform.DOKill();
        if(!enemyController.isElite)
        {
            // Start animation
            var enemySettings = GameServiceManager.Instance.enemySettings;
            var moveSpeed = Random.Range(enemySettings.minMoveDuration, enemySettings.maxMoveDuration);
            enemyController.transform.DOLocalMoveY(0, moveSpeed).OnComplete(() => {
                if (enemyController._waveData.moveVertical)
                {
                    enemyController.transform.DOMoveY(enemyController.transform.position.y + enemySettings.moveOffsetVertical, moveSpeed).SetLoops(-1, LoopType.Yoyo);
                }
            });
        }
        if (skeletonAnimation != null)
        {
            /*var animState = skeletonAnimation.AnimationState;
            animState.AddAnimation(0, "Idle", true, 0);*/
        }
        if (animator != null)
        {
            animator.SetBool("idle", true);
        }
    }
    public override void OnExit()
    {
        if(_enemy != null)
        {
            _enemy.transform.DOKill();
        }    
        if (animator != null)
        {
            animator.SetBool("idle", false);
        }
    }

    public override void UpdateState()
    {
        base.UpdateState();
        state = EnemyStates.Idle;
    }
}
