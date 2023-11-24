using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using BehaviorDesigner.Runtime;

public class ActionShooting : Action
{
    public BossController bossController;
    public SharedBool isShooting;
    public float shootDuration;
    private bool finishShoot;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }
    public override void OnStart()
    {
        finishShoot = false;
        StartCoroutine(Shoot());
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        if (finishShoot)
        {
            
            isShooting.SetValue(false);
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }

    private IEnumerator Shoot()
    {
        yield return new WaitUntil(() => { return isShooting.Value; });
        bossController.StartShot();
        yield return new WaitForSeconds(shootDuration);
        finishShoot = true;
    }
}
