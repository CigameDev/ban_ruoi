using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckCurSkill : Conditional
{
    public int phaseId;
    public int atkParternId;

    public SharedInt sharedPhaseId;
    public SharedInt shareAtkParternId;
    public override TaskStatus OnUpdate()
    {
        if(phaseId == sharedPhaseId.Value && atkParternId == shareAtkParternId.Value)
        {
            return TaskStatus.Success;
        }
        return TaskStatus.Failure;
    }
}
