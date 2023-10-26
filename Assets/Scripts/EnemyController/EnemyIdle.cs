using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyIdle : EnemyState
{
    public override void OnEnter(BaseEnemy enemy)
    {
        base.OnEnter(enemy);
        // Start animation
        /*var moveY = Random.Range(-0.15f, 0.15f);
        enemyController.transform.DOMoveY(enemyController.transform.position.y + moveY, 1f).SetLoops(-1, LoopType.Yoyo);*/
    }
    public override void OnExit()
    {
        _enemy.transform.DOKill();
    }

    public override void UpdateState()
    {
        base.UpdateState();
        state = EnemyStates.Idle;
    }
}
