using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using DG.Tweening;
using BehaviorDesigner.Runtime.Tasks.Unity.Math;

public class ActionMoveLeftRight : Action
{
   public BossController bossController;

    public Vector2 moveDirection;
    public float moveSpeed;

    public float targetX;
    private Vector2 targetPoint;
    private bool finishMoved;
    public SharedBool isMoving;

    private Vector2 oldPos = new Vector2(-100f, -100f);

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
        Debug.Log("Awake");

    }

    public override void OnStart()
    {
        targetPoint = new Vector2(targetX,bossController.transform.position.y);
        //Move();
        Debug.Log("goi vao day");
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

        if (Mathf.Abs(targetX - bossController.transform.position.x) < 0.1f)
        {
            finishMoved = true;
            bossController.transform.position = targetPoint;
        }
    }

    private void Move()
    {
        bossController.transform.DOMoveX(targetX, 2f).OnComplete(FinishMove);
    }

    private void FinishMove()
    {
        finishMoved = true;
    }


}
