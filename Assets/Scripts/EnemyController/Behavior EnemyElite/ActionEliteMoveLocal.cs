using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;
using BehaviorDesigner.Runtime;

public class ActionEliteMoveLocal : Action
{
    public BossController bossController;

    public bool changePosition = true;
    public float speedMove = 5f;
    public Vector2 targetPosition = Vector2.zero;
    private bool finishMove;
    
    public bool changeRotate;
    public float speedRotate = 30f;
    public Vector3 targetRotate = Vector3.zero;
    public Quaternion TargetQuaternion => Quaternion.Euler(targetRotate.x, targetRotate.y, targetRotate.z);
    private bool finishRotate;

    public bool useWorldPosition;
    public SharedVector3 worldPosition;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    public override void OnStart()
    {
        finishMove =  !changePosition;
        finishRotate = !changeRotate;
    }

    public override TaskStatus OnUpdate()
    {
        TriggerFinishMove();
        if (finishMove && finishRotate)
        {
            return TaskStatus.Success;
        }

        MoveLocalToTarget();
        return TaskStatus.Running;
    }

    private void TriggerFinishMove()
    {
        if (changePosition && Vector2.Distance(bossController.transform.localPosition, targetPosition) < 0.1f)
        {
            bossController.transform.localPosition = targetPosition;
            finishMove = true;
        }

        if (changeRotate && bossController.transform.localRotation == TargetQuaternion)
        {
            finishRotate = true;
        }
    }

    private void MoveLocalToTarget()
    {
        if (changePosition)
        {
            if (useWorldPosition)
            {
                targetPosition = worldPosition.Value;
            }
            bossController.transform.localPosition = Vector2.MoveTowards(bossController.transform.localPosition,
                targetPosition, speedMove * Time.deltaTime);
        }
        if (changeRotate)
        {
            bossController.transform.localRotation = Quaternion.RotateTowards(bossController.transform.localRotation
                , TargetQuaternion
                , speedRotate * Time.deltaTime);
        }
    }
}