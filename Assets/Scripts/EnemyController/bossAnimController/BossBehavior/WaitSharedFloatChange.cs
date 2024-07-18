using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaitSharedFloatChange : Action
{
    public float waitFor;
    public SharedFloat waitFloatValue;

    public override TaskStatus OnUpdate()
    {
        if (waitFloatValue.Value == waitFor)
        {
            //Debug.Log("waitFloatValue done");
            waitFloatValue.SetValue(0f);
            return TaskStatus.Success;
        }
        //Debug.Log("waitFloatValue Running");
        return TaskStatus.Running;
    }
}
