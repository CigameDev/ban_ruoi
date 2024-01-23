using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionMoveStraight : Action
{
    public UbhBullet ubhBullet;

    public float turningSpeed;
    public float moveSpeed;
    public float moveDuration;
    private bool finishMoved;
    private float angle = 0;

    public override void OnAwake()
    {
        base.OnAwake();
        if (ubhBullet == null)
        {
            ubhBullet = (UbhBullet)gameObject.GetComponent(typeof(UbhBullet));
        }
    }

    public override void OnStart()
    {
        finishMoved = false;
        if (moveDuration > 0) StartCoroutine(StopTurning());
    }

    public override TaskStatus OnUpdate()
    {
        if(!gameObject.activeSelf)
        {
            Owner.DisableBehavior();
        }
        if (finishMoved)
        {
            StopCoroutine(StopTurning());
            return TaskStatus.Success;
        }
        Move();
        return TaskStatus.Running;
    }

    private void Move()
    {
        transform.position += base.transform.up.normalized * moveSpeed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;   
    }

    IEnumerator StopTurning()
    {
        yield return new WaitForSeconds(moveDuration);
        finishMoved = true;
    }
}
