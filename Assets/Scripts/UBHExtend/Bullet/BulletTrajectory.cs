using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable] 
public class BulletTrajectory : BaseGameData
{
    public float turningSpeed;
    public float moveSpeed;
    public float waitAfterReach;
    [Header("Target")]
    public float maxDistance;
    public float targetAngle;
}