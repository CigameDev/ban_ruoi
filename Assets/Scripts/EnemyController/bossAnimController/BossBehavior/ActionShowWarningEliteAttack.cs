using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// truoc khi tan cong doi voi nhung con elite hoac champion khong co tu luc
/// </summary>
public class ActionShowWarningEliteAttack : Action
{
    public BossController bossController;
    public bool isShow;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    public override void OnStart()
    {
        bossController.ShowWarningAttakElite(isShow);
    }

    public override TaskStatus OnUpdate()
    {
        return TaskStatus.Success;
    }
}
