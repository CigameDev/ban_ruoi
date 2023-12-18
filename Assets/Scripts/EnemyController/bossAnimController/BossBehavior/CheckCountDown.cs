using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckCountDown : Conditional
{
    public SharedFloat countdownTimer;

    public override TaskStatus OnUpdate()
    {
        if (countdownTimer.Value <= 0f)
        {
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }
}
