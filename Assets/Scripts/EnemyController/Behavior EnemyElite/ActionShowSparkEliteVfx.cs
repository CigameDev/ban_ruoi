using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionShowSparkEliteVfx : Action
{
    public BossController bossController;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    public override void OnStart()
    {
        bossController.ShowSparkEliteVfx();
    }

    public override TaskStatus OnUpdate()
    {
        return TaskStatus.Success;
    }
}
