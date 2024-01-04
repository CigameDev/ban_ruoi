using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;
using BehaviorDesigner.Runtime;
using DG.Tweening;

public class ActionFollow : Action
{
    public BossController bossController;

    [Header("To Player Pos")]
    public float followDuration = 1;
    public float moveSpeed = 1;
    public float modifiedY;
    public string playerTagName = "Player";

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
        StartCoroutine(TriggerFinishMove());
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
        FollowPlayer();
        return TaskStatus.Running;
    }

    public Vector3 GetTargetPosition()
    {
        var targetTransform = UbhUtil.GetTransformFromTagName(playerTagName);
        if (targetTransform == null) return Vector3.zero;
        var moveToY = transform.position.y;
        if (modifiedY != 0) moveToY = modifiedY;
        var targetPos = new Vector3(targetTransform.position.x, moveToY, 0);
        return targetPos;
    }

    private IEnumerator TriggerFinishMove()
    {
        yield return new WaitForSeconds(followDuration);
        finishMoved = true;
    }

    private void FollowPlayer()
    {
        var targetPos = GetTargetPosition();
        var step = moveSpeed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, targetPos, step);
    }
}