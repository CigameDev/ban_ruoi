using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;
using BehaviorDesigner.Runtime;

public class SetSharedBoolValue : Action
{
    public bool Value;
    public SharedBool sharedBool;

    public override void OnStart()
    {
        sharedBool.SetValue(Value);
    }

    public override TaskStatus OnUpdate()
    {
        return TaskStatus.Success;
    }
}
