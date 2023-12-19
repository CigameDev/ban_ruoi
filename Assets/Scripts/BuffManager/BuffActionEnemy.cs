using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffActionEnemy : BuffAbstract
{
    public EnemyActionCanSub applyAction;

    public EnemyActionCanSub endAction;

    public List<AbilitiParams> abilitiParams;

    private EnemyController enemyController;


    public BuffActionEnemy(ScriptableBuff buff, GameObject obj) : base(buff, obj)
    {
        //Getting MovementComponent, replace with your own implementation
        enemyController = obj.GetComponent<EnemyController>();
        SubscribeAction(applyAction, ApplyEffect);
        SubscribeAction(endAction, End);
    }

    private void SubscribeAction(EnemyActionCanSub selected, System.Action method)
    {
        switch (selected)
        {
            case EnemyActionCanSub.Spawned:
                enemyController.actionSpawned += method;
                break;
            case EnemyActionCanSub.Died:
                enemyController.actionDied += method;
                break;
            case EnemyActionCanSub.Hit:
                enemyController.actionHit += method;
                break;
            case EnemyActionCanSub.Destroy:
                enemyController.actionDestroy += method;
                break;
            case EnemyActionCanSub.Moving:
                enemyController.actionMoving += method;
                break;
            case EnemyActionCanSub.Stoped:
                enemyController.actionStoped += method;
                break;
            case EnemyActionCanSub.Attacking:
                enemyController.actionAttacking += method;
                break;
        }
    }

    public override void End()
    {
        throw new System.NotImplementedException();
    }

    protected override void ApplyEffect()
    {
        throw new System.NotImplementedException();
    }

    protected override void ApplyTick()
    {
        throw new System.NotImplementedException();
    }
}

public enum EnemyActionCanSub
{
    None,
    Spawned,
    Hit,
    Died,
    Destroy,
    Moving,
    Stoped,
    Attacking
}