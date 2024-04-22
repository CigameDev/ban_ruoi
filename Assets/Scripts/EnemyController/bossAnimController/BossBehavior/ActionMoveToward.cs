using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;
using BehaviorDesigner.Runtime;
using DG.Tweening;

public class ActionMoveToward : Action
{
    public BossController bossController;

    public float moveDuration = 1f;
    public float moveSpeed;
    public bool isSpeedBased;

    [Header("To Center of Moving Field")]
    public bool ToCenter;

    [Header("To Grid")]
    public int moveToCol = -1;
    public int moveToRow = -1;
    public bool ToGridCenter;
    public float stopOffset;

    [Header("To Player Pos")]
    public bool toPlayerLastPos;
    public bool toPlayerLastPosY;
    public float modifiedY;
    public string playerTagName = "Player";

    [Header("To World Pos")]
    public bool enableToWorldPos;
    public Vector3 toWorldPos;

    private bool finishMoved;
    public SharedBool isMoving;

    private Vector3 toPoint;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    public override void OnStart()
    {
        finishMoved = false;
        toPoint = bossController.ToArea(ToCenter);
        if (ToGridCenter) toPoint = bossController.GetGridCenter();
        if (moveToCol != -1 && moveToRow != -1)
        {
            toPoint = bossController.GetGridCellPosition(moveToCol, moveToRow);
            
        }
        if (toPlayerLastPos)
        {
            toPoint = GetTargetPosition();

        }
        if (enableToWorldPos)
        {
            toPoint = toWorldPos;
        }

        isMoving.SetValue(true);
        if (moveDuration >= 0)
        {
            StartCoroutine(TriggerFinishMove());
        }
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        if (finishMoved)
        {
            isMoving.SetValue(false);
            return TaskStatus.Success;
        }
        Move();
        return TaskStatus.Running;
    }

    public Vector3 GetTargetPosition()
    {
        var targetTransform = UbhUtil.GetTransformFromTagName(playerTagName);
        if (targetTransform == null)
        {
            finishMoved = true;
            return transform.position;
        }
        var moveToY = transform.position.y;
        if (modifiedY != 0) moveToY = modifiedY;
        if(toPlayerLastPosY) moveToY = targetTransform.position.y;
        var targetPos = new Vector3(targetTransform.position.x, moveToY, 0);
        return targetPos;
    }

    private IEnumerator TriggerFinishMove()
    {
        yield return new WaitForSeconds(moveDuration);

        finishMoved = true;
    }

    private void Move()
    {
        var targetPos = toPoint;
        var step = moveSpeed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, step);
        if (moveDuration < 0 && Vector3.Distance(transform.position, targetPos) <= stopOffset)
        {
            finishMoved = true;
        }
    }
}