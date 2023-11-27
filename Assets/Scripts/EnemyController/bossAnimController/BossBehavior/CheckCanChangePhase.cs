using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckCanChangePhase : Conditional
{
    public BossController bossController;

    public SharedBool isShooting;
    public SharedBool isMoving;

    public SharedBool canMove;
    public SharedBool canAttack;

    public SharedInt phaseId;

    public SharedBool phaseChanging;

    private bool canChangePhase;

    private BossData bossData;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    public override void OnStart()
    {
        canChangePhase = false;
        Debug.Log("canChangePhase");
        bossData = bossController.GetBossData();
    }

    public override TaskStatus OnUpdate()
    {
        
        if (canChangePhase && !isMoving.Value && !isShooting.Value)
        {
            return TaskStatus.Success;
        }
        CheckBossHP();
        return TaskStatus.Failure;
    }

    private void CheckBossHP()
    {
        var hp = bossController.GetBossHP();
        var phases = bossData.listPhases;
        var curPhase = bossController.GetPhase();
        for (var i = 0; i < phases.Count; i++)
        {
            var phase = phases[i];
            if (hp <= phase.hpThreshold * bossController.maxHp && curPhase < phase.phase)
            {
                bossController.UpdatePhase(phase.phase);
                canChangePhase = true;
                break;
            }
        }
    }
}
