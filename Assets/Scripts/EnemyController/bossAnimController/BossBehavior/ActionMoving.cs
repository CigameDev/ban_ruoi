using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;
using BehaviorDesigner.Runtime;
using DG.Tweening;

public class ActionMoving : Action
{
    public BossController bossController;
    public bool ToCenter;
    public bool ToGridCenter;
    public float moveDuration = 1f;
    private bool finishMoved;
    public SharedBool canMove;
    public SharedBool isMoving;

    public override void OnAwake()
    {
        if(bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    public override void OnStart()
    {
        var toPoint = bossController.ToArea(ToCenter);
        if (ToGridCenter) toPoint = bossController.GetGridCenter();
        isMoving.SetValue(true);
        bossController.transform.DOMove(toPoint, moveDuration).OnComplete(() => {
            finishMoved = true;
        });
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        if (finishMoved)
        {
            finishMoved = false;
            isMoving.SetValue(false);
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }
}
