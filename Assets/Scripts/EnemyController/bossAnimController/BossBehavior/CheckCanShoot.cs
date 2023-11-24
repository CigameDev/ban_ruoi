using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckCanShoot : Conditional
{
    public SharedBool canShoot;

    public override TaskStatus OnUpdate()
    {
        if (canShoot.Value) return TaskStatus.Success;
        return TaskStatus.Failure;
    }
}
