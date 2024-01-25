using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionMoveToDistance : Action
{
    public UbhBullet ubhBullet;
    public bool finishMoved;
    public float moveSpeed;
    public float toDistance;

    private Vector3 startPos;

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
        finishMoved = false;
        startPos = transform.position;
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
        var distance = Vector3.Distance(startPos, transform.position);
        if(distance < toDistance)
        {
            transform.position += base.transform.up.normalized * moveSpeed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
        } else
        {
            finishMoved = true;
        }
    }


}
