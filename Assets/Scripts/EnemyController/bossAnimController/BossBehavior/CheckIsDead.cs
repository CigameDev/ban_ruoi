using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using System;
using UnityEngine;

public class CheckIsDead : Conditional
{
    public SharedBool dead;

    public override void OnStart()
    {
        Debug.Log("On Check is Dead");
    }

    public override TaskStatus OnUpdate()
    {
        if (dead.Value) return TaskStatus.Success;
        return TaskStatus.Failure;
    }
}
