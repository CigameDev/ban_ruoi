using System;
using System.Collections;
using System.Collections.Generic;
using SpaceShip.Core;
using UnityEngine;

public interface ILinearConfig 
{
    public void UpdateBetweenDelay(float value);

    float GetBetweenDelay();
}

public interface IChangeBulletNumber
{
    public void UpdateBulletNum(int newBulletNum);
    public int GetCurrentBulletNum();
}

