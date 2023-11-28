using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;

public class CheckIsMovingLock : Conditional
{
    public SharedBool isLock;
    public override TaskStatus OnUpdate()
    {
        if (!isLock.Value) return TaskStatus.Success;
        return TaskStatus.Running;
    }
}
