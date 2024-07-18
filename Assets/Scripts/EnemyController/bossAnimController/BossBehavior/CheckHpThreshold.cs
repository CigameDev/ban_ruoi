using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckHpThreshold : Conditional
{
    public SharedFloat currentHPPercent;

    public float HpThreshold;

    private bool isTriggered;
    public override void OnAwake()
    {
        isTriggered = false;
    }

    public override TaskStatus OnUpdate()
    {
        if (!isTriggered && currentHPPercent.Value <= HpThreshold)
        {
            isTriggered = true;
            return TaskStatus.Success;
        }
        return TaskStatus.Failure;
    } 
}
