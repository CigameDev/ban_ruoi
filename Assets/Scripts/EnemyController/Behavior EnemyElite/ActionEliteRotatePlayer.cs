using BehaviorDesigner.Runtime.Tasks;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using UnityEngine;

public class ActionEliteRotatePlayer : Action
{
    public BossController bossController;
    public string tagetTagName = "Player";
    public bool reset;
    public float speed = 3;
    public float rotateDuration = 0.5f;
    private bool finishRotate;
    public float radiusPos;
    public SharedVector2 targetPos;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }
    public override void OnStart()
    {
        finishRotate = false;
        StartCoroutine(StopRotate());
    }

    public override TaskStatus OnUpdate()
    {
        if (finishRotate)
        {
            return TaskStatus.Success;
        }
        Rotate();
        return TaskStatus.Running;
    }

    private void Rotate()
    {
        var targetTransform = UbhUtil.GetTransformFromTagName(tagetTagName);
        var aimPos = targetTransform.position;
        if (radiusPos > 0)
        {
            aimPos = aimPos + (new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f),0f)) * radiusPos;
        }

        targetPos.SetValue((Vector2)aimPos);
        
        // var angle = UbhUtil.GetAngleFromTwoPosition(bossController.transform, targetTransform, UbhUtil.AXIS.X_AND_Y);
        var angle = UbhUtil.GetAngleFromTwoPosition(bossController.transform.position, aimPos, UbhUtil.AXIS.X_AND_Y);
        bossController.gameObject.transform.SetEulerAnglesZ(angle + 180);
        //bossController.gameObject.transform.DORotate(target, rotateDuration).OnComplete(() => { finishRotate = true; });
    }

    private IEnumerator StopRotate()
    { 
        yield return new WaitForSeconds(rotateDuration);
        finishRotate = true;
        bossController.ResetSkePosition();
    }
}