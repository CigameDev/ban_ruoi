using ScriptableObjects;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffActionEnemy : BuffAbstract
{
    private EnemyController enemyController;

    private BuffEnemy _buff;

    public BuffActionEnemy(BuffEnemy buff, GameObject obj) : base(buff, obj)
    {
        //Getting MovementComponent, replace with your own implementation
        _buff = buff;
        enemyController = obj.GetComponent<EnemyController>();
        SubscribeAction(buff.applyEvent, ApplyEffect);
        SubscribeAction(buff.endEvent, End);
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
        
    }

    protected override void ApplyEffect()
    {
        foreach (AbilitiParams param in _buff.abilitiParams)
        {
            switch (param.key)
            {
                case AbilitiParamsKey.DamageReduce:
                    break;
            }
        }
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