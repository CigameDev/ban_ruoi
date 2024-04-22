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
    
    public float moveDuration = 1f;
    public bool isSpeedBased;

    [Header("To Center of Moving Field")]
    public bool ToCenter;

    [Header("To Grid")]
    public int moveToCol = -1;
    public int moveToRow = -1;
    public bool ToGridCenter;

    [Header("To Player Pos")]
    public bool toPlayerLastPos;
    
    public float modifiedY;
    public string playerTagName = "Player";

    private bool finishMoved;
    public SharedBool isMoving;

    private Tweener tweener;

    private Vector3 toPoint;

    public override void OnAwake()
    {
        if(bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    public override void OnStart()
    {
        finishMoved = false;
        toPoint = bossController.ToArea(ToCenter);
        if (ToGridCenter) toPoint = bossController.GetGridCenter();
        if(moveToCol != -1 && moveToRow != -1)
        {
            toPoint = bossController.GetGridCellPosition(moveToCol, moveToRow);
        }
        if (toPlayerLastPos)
        {
            toPoint = GetTargetPosition();
            
        }
        isMoving.SetValue(true);
        tweener = bossController.transform.DOMove(toPoint, moveDuration).SetSpeedBased(isSpeedBased);
        
        StartCoroutine(TriggerFinishMove());
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        if (finishMoved)
        {
            isMoving.SetValue(false);
            return TaskStatus.Success;
        }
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
        var targetPos = new Vector3(targetTransform.position.x, moveToY, 0);
        return targetPos;
    }

    private IEnumerator TriggerFinishMove()
    {
        yield return new WaitForSeconds(moveDuration);
        
        finishMoved = true;
    }
}