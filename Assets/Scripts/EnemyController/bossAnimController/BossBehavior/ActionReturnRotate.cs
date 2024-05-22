using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionReturnRotate : Action
{
    public BossController bossController;
    public float rotateDuration = 0.5f;
    private bool finishRotate;
    private float updateCD;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }
    public override void OnStart()
    {
        finishRotate = false;
        updateCD = rotateDuration;
        Rotate();
    }

    public override TaskStatus OnUpdate()
    {
        updateCD -= Time.deltaTime;
        if (finishRotate || updateCD < 0)
        {
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }

    private void Rotate()
    {
        bossController.gameObject.transform.DORotate(Vector3.zero, rotateDuration).OnComplete(() => { finishRotate = true; });

        bossController.ResetSkePosition();
    }
}