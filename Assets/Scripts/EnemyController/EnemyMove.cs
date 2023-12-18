using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMove : EnemyState
{
    public override void OnEnter(BaseEnemy enemy)
    {
        base.OnEnter(enemy);
        // Start animation
        if (animator != null)
        {
            animator.SetBool("move", true);
        }
    }
    public override void OnExit()
    {
        if (enemyController.gameObject != null && !enemyController._pathData.isLoop) _enemy.transform.DOKill();
        if (animator != null)
        {
            animator.SetBool("move", false);
        }
    }

    public override void UpdateState()
    {
        base.UpdateState();
        state = EnemyStates.Move;
    }
}
