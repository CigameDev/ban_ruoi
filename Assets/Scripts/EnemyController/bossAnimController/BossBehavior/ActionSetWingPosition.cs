using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using com.ootii.Messages;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionSetWingPosition : Action
{
    public BossController bossController;
    private bool isFinish;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }
    public override void OnStart()
    {
        isFinish = false;
        MessageDispatcher.SendMessage(EventsMessages.ON_WING_2_START, 0f);
        isFinish = true;
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        if (isFinish)
        {
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }
}