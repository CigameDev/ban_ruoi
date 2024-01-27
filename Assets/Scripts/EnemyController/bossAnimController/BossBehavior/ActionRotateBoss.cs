using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;
using BehaviorDesigner.Runtime;
using DG.Tweening;
public class ActionRotateBoss : Action
{
    public BossController bossController;
    public float targetRotation;
    private Transform skeTransform;
    private bool doneRotate = false;
    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }

        skeTransform = bossController.gameObject.GetComponentInChildren<SkeletonAnimation>().transform;
    }

    public override void OnStart()
    {
        doneRotate = false;
        skeTransform.DORotate(Vector3.forward * targetRotation, 1f).OnComplete(() => doneRotate = true);
    }
    public override TaskStatus OnUpdate()
    {
        if(doneRotate)
        {
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }
}
