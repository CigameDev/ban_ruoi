using BehaviorDesigner.Runtime;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyState
{
    public BaseEnemy _enemy;

    public EnemyController enemyController;

    public EnemyStates state;

    public SkeletonAnimation skeletonAnimation;

    public Animator animator;

    public virtual void OnEnter(BaseEnemy enemy)
    {
        _enemy = enemy;
        enemyController = _enemy.GetComponent<EnemyController>();
        skeletonAnimation = _enemy.GetComponentInChildren<SkeletonAnimation>();
        animator = _enemy.GetComponentInChildren<Animator>();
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

    public virtual bool IsDisableAction()
    {
        return false;
    }

    public virtual void RequestResumeOnExit()
    {
        
    }
}

public enum EnemyStates
{
    None,
    Idle,
    Atk,
    Move,
    Frozen
}
