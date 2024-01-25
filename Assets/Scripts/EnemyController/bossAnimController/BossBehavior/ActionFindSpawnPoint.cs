using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionFindSpawnPoint : Action
{
    public Vector3 topLeftPos;
    public Vector3 bottomRightPos;

    public SharedVector3 spawnPos;

    public override void OnStart()
    {
        var randomX = Random.Range(topLeftPos.x, bottomRightPos.x);
        var randomY = Random.Range(topLeftPos.y, bottomRightPos.y);
        Vector3 toPoint = new Vector3(randomX, randomY, 0);
        spawnPos.SetValue(toPoint);
    }

    public override TaskStatus OnUpdate()
    {
        return TaskStatus.Success;
    }
}
