using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime.Tasks;
using Spine.Unity.Examples;

public class ActionSpawnSpinePsywaveMB02 : Action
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
        bossController.SpawnSpinePsywave_MB02();
    }

    public override TaskStatus OnUpdate()
    {
       
        return TaskStatus.Success;
    }
}
