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
    }
    public override void OnExit()
    {
        if (!enemyController._pathData.isLoop) _enemy.transform.DOKill();
    }

    public override void UpdateState()
    {
        base.UpdateState();
        state = EnemyStates.Move;
    }
}
