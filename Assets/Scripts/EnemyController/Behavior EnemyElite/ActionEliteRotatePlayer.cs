using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionEliteRotatePlayer : Action
{
    public BossController bossController;
    public string tagetTagName = "Player";
    public bool reset;
    public float speed = 3;
    public float rotateDuration = 0.5f;
    private bool finishRotate;
    public SharedVector2 targetPlayer;
    public SharedFloat stopRotateFloat;
    private float rotateTime;
    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }
    public override void OnStart()
    {
        stopRotateFloat.SetValue(0f);
        finishRotate = false;
        rotateTime = 0f;
        //StartCoroutine(StopRotate());
    }

    public override TaskStatus OnUpdate()
    {
        if((float)stopRotateFloat.GetValue() == 1f)
        {
            finishRotate = true;
            stopRotateFloat.SetValue(0f);
        }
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
        if(targetTransform == null)
        {
            return;
        }
        var angle = UbhUtil.GetAngleFromTwoPosition(bossController.transform, targetTransform, UbhUtil.AXIS.X_AND_Y);
        bossController.gameObject.transform.SetEulerAnglesZ(angle + 180);
        //bossController.gameObject.transform.DORotate(target, rotateDuration).OnComplete(() => { finishRotate = true; });

        StopEliteRotate();
    }

    private IEnumerator StopRotate()
    { 
        yield return new WaitForSeconds(rotateDuration);
        finishRotate = true;
        bossController.ResetSkePosition();
        Vector2 x = GameManager.Instance.transformPlayer.position;
        targetPlayer.SetValue(x);

    }

    private void StopEliteRotate()
    {
        rotateTime += Time.deltaTime;
        if (rotateTime < rotateDuration) return;
        finishRotate = true;
        bossController.ResetSkePosition();
        Vector2 x = GameManager.Instance.transformPlayer.position;
        targetPlayer.SetValue(x);
    }
}