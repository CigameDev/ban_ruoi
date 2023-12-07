using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionShowPoweVfx : Action
{
    public BossController bossController;
    public bool finishTask;

    public float timePowerVfx;//thoi gian tu luc

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    public override void OnStart()
    {
        StartCoroutine(TriggerFinishTask());
    }

    public override TaskStatus OnUpdate()
    {
        if (finishTask)
        {
            finishTask = false;
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }

    
    private IEnumerator TriggerFinishTask()
    {
        bossController?.TriggerPowerVfx(true);
        yield return new WaitForSeconds(timePowerVfx);
        bossController.TriggerPowerVfx(false);
        finishTask = true;
    }
}
