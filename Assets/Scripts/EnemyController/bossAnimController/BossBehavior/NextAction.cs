using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;
using BehaviorDesigner.Runtime;
using DG.Tweening;

public class NextAction : Action
{
    public BossController bossController;

    [Header("status bool")]
    public SharedBool canAtk;
    public SharedBool canMove;
    public SharedBool isShooting;
    public SharedBool isMoving;
    public SharedBool phaseChanging;

    [Header("Atk Param")]
    public SharedInt phaseId;
    public SharedInt atkParternId;

    [Header("offtimeCD")]
    public SharedFloat offtimeCD;
    private bool offtimeEnd;
    private bool onCd;


    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    public override void OnStart()
    {
        Debug.Log("NextAction OnStart");
        offtimeEnd = false;
        bossController.ResetBossShot();
        isShooting.SetValue(false);
        StartCoroutine(StartCD());
        //canMove.SetValue(true);
    }

    public override TaskStatus OnUpdate()
    {
        if (phaseChanging.Value)
        {
            StopCoroutine(StartCD());
            return TaskStatus.Failure;
        }
        if(offtimeEnd)
        {
            ChooseNextAtk();
            canAtk.SetValue(true);
            canMove.SetValue(false);
            onCd = false;
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }

    private IEnumerator StartCD()
    {
        onCd = true;
        yield return new WaitForSeconds(offtimeCD.Value);

        //yield return new WaitUntil(() => { return !isMoving.Value; });

        isShooting.SetValue(false);
        offtimeEnd = true;
    }

    private void ChooseNextAtk()
    {
        UbhShotCtrl atkPartern = bossController.ChooseAtkPartern();
        bossController.curShotCtrl = atkPartern;
        phaseId.SetValue(atkPartern.phase + 1);
        atkParternId.SetValue(atkPartern.atkParternId);
        Debug.Log($"atkParternId {atkParternId.Value} {offtimeCD.Value}");
    }
}
