using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckCanAttack : Conditional
{
    public BossController boss;

    public override TaskStatus OnUpdate()
    {
        if (boss.CheckState() == EnemyStates.Idle) return TaskStatus.Success;
        return TaskStatus.Failure;
    }
}
