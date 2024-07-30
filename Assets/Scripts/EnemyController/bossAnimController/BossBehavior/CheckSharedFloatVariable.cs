using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using System.Collections;
using UnityEngine;

public class CheckSharedFloatVariable : Conditional
{
    public SharedFloat sharedFloat;
    public float checkFor;
    public override TaskStatus OnUpdate()
    {
        if (sharedFloat.Value == checkFor)
        {
            sharedFloat.SetValue(0f);
            return TaskStatus.Success;
        }
        return TaskStatus.Failure;
    }
}
