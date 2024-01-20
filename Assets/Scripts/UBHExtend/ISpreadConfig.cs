using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISpreadConfig
{
    public void UpdateShiftAngle(float value);
    public void UpdateWayNum(int numb,bool alsoBulletNum = false);

    public int GetCurrentWayNum();
    public float GetCurrentShiftAngle();
}
