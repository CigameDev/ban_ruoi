using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionMoveTurning : Action
{
    public UbhBullet ubhBullet;
    
    public float turningSpeed;
    public float moveSpeed;
    public float moveDuration;
    public float stopAngle = -1;

    private bool finishMoved;
    private float angle = 0;

    public override void OnAwake()
    {
        base.OnAwake();
        if(ubhBullet == null)
        {
            ubhBullet = (UbhBullet)gameObject.GetComponent(typeof(UbhBullet));
        }
    }

    public override void OnStart()
    {
        angle = 0;
        finishMoved = false;
        if (moveDuration > 0) StartCoroutine(StopMoving());
    }

    public override TaskStatus OnUpdate()
    {
        if (!gameObject.activeSelf)
        {
            Owner.DisableBehavior();
        }
        if (finishMoved)
        {
            return TaskStatus.Success;
        }
        Move();
        return TaskStatus.Running;
    }

    private void Move()
    {
        angle += turningSpeed * Time.deltaTime;
        transform.AddEulerAnglesZ(angle);
        transform.position += base.transform.up.normalized * moveSpeed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
        if(moveDuration <= 0 && angle >= stopAngle)
        {
            StopCoroutine(StopMoving());
            finishMoved = true;
        }
    }

    IEnumerator StopMoving()
    {
        yield return new WaitForSeconds(moveDuration);
        finishMoved = true;
    }
}
