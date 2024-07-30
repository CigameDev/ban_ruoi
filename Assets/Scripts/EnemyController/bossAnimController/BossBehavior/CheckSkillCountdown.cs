using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckSkillCountDown : Conditional
{
    public SharedFloat countdownTimer;
    public bool triggerOnce;
    public override TaskStatus OnUpdate()
    {
        if (countdownTimer.Value <= 0f)
        {
            if (triggerOnce)
            {
                countdownTimer.SetValue(1e20f);
            }
            return TaskStatus.Success;
        }
        return TaskStatus.Failure;
    }
}
