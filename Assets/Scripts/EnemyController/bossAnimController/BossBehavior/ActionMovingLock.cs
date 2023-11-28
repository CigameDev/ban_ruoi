using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;
using BehaviorDesigner.Runtime;
using DG.Tweening;

public class ActionMovingLock : Action
{
    public BossController bossController;
    public SharedBool isLock;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    public override void OnStart()
    {
        isLock.SetValue(true);
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        return TaskStatus.Success;
    }
}
