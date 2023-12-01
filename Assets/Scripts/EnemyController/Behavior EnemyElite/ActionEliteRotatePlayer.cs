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
    public float rotateSpeed = 0.5f;
    private bool finishRotate;

    private Transform player;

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
        player = UbhUtil.GetTransformFromTagName(tagetTagName);
        Rotate();
    }

    public override TaskStatus OnUpdate()
    {
        if (finishRotate)
        {
            return TaskStatus.Success;
        }
        //bossController.Rotate(player, rotateSpeed);
        return TaskStatus.Running;
    }

    public void Rotate()
    {
        bossController.gameObject.transform.DOLookAt(player.position, rotateSpeed).OnComplete(() => { finishRotate = true; });
    }




}
