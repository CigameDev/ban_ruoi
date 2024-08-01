using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotConditionCheckExists : ICondition
{
    public UbhBullet bullet;
    public bool IsMeetCondition()
    {
        if (bullet != null && bullet.isActiveAndEnabled) return false;
        return true;
    }

    public void RegisterListenConditionChanged(Action callback)
    {
    }

    public void UnRegisterConditionChanged(Action callback)
    {
    }
}
