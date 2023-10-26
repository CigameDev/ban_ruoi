using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyState
{
    public BaseEnemy _enemy;

    public EnemyController enemyController;

    public EnemyStates state;

    public virtual void OnEnter(BaseEnemy enemy)
    {
        _enemy = enemy;
        enemyController = _enemy.GetComponent<EnemyController>();
    }
    public virtual void OnUpdate()
    {
    }
    public virtual void OnHurt()
    {
    }
    public virtual void OnExit()
    {
    }

    public virtual void UpdateState()
    {
    }
}

public enum EnemyStates
{
    None,
    Idle,
    Atk,
    Move
}
