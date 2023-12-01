using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;


public class ActionMoveLeftRight : Action
{
   public BossController bossController;

    public Vector2 moveDirection;
    public float moveSpeed;

    public float targetX;
    private Vector2 targetPoint;
    private bool finishMoved;
    public SharedBool isMoving;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    public override void OnStart()
    {
        targetPoint = new Vector2(targetX,transform.position.y);
    }

    public override TaskStatus OnUpdate()
    {
        TriggerFinishMove();
        if (finishMoved)
        {
            finishMoved = false;
            isMoving.SetValue(false);
            return TaskStatus.Success;
        }
        bossController.MoveByDirection(moveDirection, moveSpeed);
        return TaskStatus.Running;
    }

    private void TriggerFinishMove()
    {
        if (Vector2.Distance(transform.position, targetPoint) < 0.02f)
        {
            finishMoved = true;
            transform.position = targetPoint;
        }
    }


}
