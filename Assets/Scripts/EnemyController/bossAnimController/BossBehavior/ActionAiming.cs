using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using com.ootii.Messages;
using UnityEngine.Events;

public class ActionAiming : Action
{
    public BossController bossController;
    public float aimDuration;
    public float lockDuration;
    private bool finishAim;
    public UnityEvent onDoneAim;
    public UnityEvent onDoneLock;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }
    public override void OnStart()
    {
        finishAim = false;
        StartCoroutine(Aiming());
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        if (finishAim)
        {
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }

    private IEnumerator Aiming()
    {
        bossController.StartAim();
        yield return new WaitForSeconds(aimDuration);
        bossController.StopAim();
        onDoneLock?.Invoke();
        yield return new WaitForSeconds(lockDuration);
        bossController.DisableAimingLine();
        finishAim = true;
        onDoneAim?.Invoke();
    }
}
