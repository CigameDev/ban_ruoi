using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionEliteMoveLocal : Action
{
    public BossController bossController;
    public float speedMove = 5f;
    public Vector2 targetPosition = Vector2.zero;

    private bool finishMove;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }
    public override void OnStart()
    {
        finishMove = false;
    }
    public override TaskStatus OnUpdate()
    {
        TriggerFinishMove();
        if (finishMove)
        {
            return TaskStatus.Success;
        }
        MoveLocalToTarget();
        return TaskStatus.Running;
    }

    private void TriggerFinishMove()
    {
        if (Vector2.Distance(bossController.transform.localPosition, targetPosition) < 0.1f)
        {
            bossController.transform.localPosition = targetPosition;
            finishMove = true;
        }
    }

    private void MoveLocalToTarget()
    {
        bossController.transform.localPosition = Vector2.MoveTowards(bossController.transform.localPosition, targetPosition, speedMove * Time.deltaTime);
    }

}
