using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UseSkill : Action
{
    public BossController bossController;
    public UbhShotCtrl shotCtrl;

    public override TaskStatus OnUpdate()
    {
        if (bossController.CheckState() == EnemyStates.Idle) return TaskStatus.Success;
        return TaskStatus.Failure;
    }
}
