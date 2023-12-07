using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;
using BehaviorDesigner.Runtime;

public class ActionResetCountDown : Action
{
    public BossController bossController;

    public float initValue;

    public SharedFloat countdownTimer;

    public override void OnAwake()
    {

    }

    public override void OnStart()
    {
        countdownTimer.SetValue(initValue);
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        return TaskStatus.Success;
    }
}
