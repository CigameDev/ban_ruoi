using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckFrozen : Conditional
{
    public SharedBool isFrozen;

    public override void OnAwake()
    {
       
    }

    public override TaskStatus OnUpdate()
    {
        if (!isFrozen.Value) return TaskStatus.Success;
        return TaskStatus.Running;
    }
}
