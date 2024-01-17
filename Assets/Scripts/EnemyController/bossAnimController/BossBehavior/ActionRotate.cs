using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionRotate : Action
{
    public BossController bossController;
    public string tagetTagName = "Player";
    public bool reset;
    public float rotateDuration = 0.5f;
    private bool finishRotate;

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
        Rotate();
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        if (finishRotate)
        {
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }

    private void Rotate()
    {
        //var targetTransform = UbhUtil.GetTransformFromTagName(tagetTagName);
        //var angle = UbhUtil.GetAngleFromTwoPosition(bossController.transform, targetTransform, UbhUtil.AXIS.X_AND_Y);
        //var target = new Vector3(0, 0, angle - 180);
        //if (reset)
        //{
        //    target = Vector3.zero;
        //}
        bossController.gameObject.transform.DORotate(Vector3.zero, rotateDuration).OnComplete(() => { finishRotate = true; });
        bossController.ResetSkePosition();

        
    }

   
}