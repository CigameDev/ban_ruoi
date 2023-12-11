using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;

public class CheckIsMovingLock : Action
{
    public bool needCheckMinions;
    public SharedBool isLock;

    private BossController bossController;

    public override TaskStatus OnUpdate()
    {
        if (needCheckMinions)
        {
            CheckMinions();
        }
        if (!isLock.Value) return TaskStatus.Success;
        return TaskStatus.Running;
    }

    private void CheckMinions()
    {
        if(bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
        var hasMinions = bossController.CheckMinionsExist();
        if (!hasMinions)
        {
            isLock.SetValue(false);
        }
    }
}
