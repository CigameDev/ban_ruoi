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
    public bool waitforShooting;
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
            StopCoroutine(Shoot());
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }

    private IEnumerator Shoot()
    {
        bossController.StartShot();
        yield return new WaitForSeconds(shootDuration);
        finishShoot = true;
    }
}
