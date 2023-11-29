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
    public bool followPlayer;
    public float followDuration;

    public bool toPlayerLastPos;
    
    public float modifiedY;
    public string playerTagName = "Player";

    private bool finishMoved;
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
        if(moveToCol != -1 && moveToRow != -1)
        {
            toPoint = bossController.GetGridCellPosition(moveToCol, moveToRow);
            Debug.Log($"toPoint {toPoint}");
        }
        if (toPlayerLastPos)
        {
            toPoint = GetTargetPosition();
            
        }
        isMoving.SetValue(true);

        var duration = moveDuration;
        if (followPlayer)
        {
            duration = followDuration;
        }

        var tweener = bossController.transform.DOMove(toPoint, duration).SetSpeedBased(isSpeedBased);
        if (followPlayer)
        {
            StartCoroutine(TriggerFinishMove());
            tweener.OnUpdate(() => {
                tweener.ChangeEndValue(GetTargetPosition(), newDuration: tweener.Duration() - tweener.Elapsed(), true);    
            });

        }
        tweener.OnComplete(() =>
        {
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

    public Vector3 GetTargetPosition()
    {
        var targetTransform = UbhUtil.GetTransformFromTagName(playerTagName);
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