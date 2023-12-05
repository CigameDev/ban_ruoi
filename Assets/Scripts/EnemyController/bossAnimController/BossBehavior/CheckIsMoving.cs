using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using System;
using UnityEngine;

public class CheckIsMoving : Conditional
{
    public SharedBool isMoving;

    public override void OnStart()
    {
        Debug.Log("On Check is moving start");
    }

    public override TaskStatus OnUpdate()
    {
        if (!isMoving.Value) return TaskStatus.Success;
        return TaskStatus.Failure;
    }
}
