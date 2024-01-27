using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckBoolPosPlayer : Conditional
{
    public bool valueBool;

    public override TaskStatus OnUpdate()
    {
        if(UIManager.Instance.IsPlaneRightScreen() == valueBool)
        {
            return TaskStatus.Success;
        }
        return TaskStatus.Failure;
    }
}
