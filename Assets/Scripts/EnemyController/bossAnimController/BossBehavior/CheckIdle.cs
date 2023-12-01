using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;

public class CheckIdle : Conditional
{
    public SharedBool canAtk;
    public SharedBool canMove;
    public override TaskStatus OnUpdate()
    {
        if (!canAtk.Value && !canMove.Value) return TaskStatus.Success;
        return TaskStatus.Failure;
    }
}