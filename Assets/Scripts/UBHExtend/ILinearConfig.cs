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


public interface ICustomFindTarget
{
    void UpdateSelectTargetPattern(ISelectPosition _selectPosition);
    ISelectPosition GetCurrentSelectTargetPattern();
}

public interface ICustomMovePattern
{
    void UpdateMovePattern(IMoveCtrl _moveCtrl);
    IMoveCtrl GetCurrentMovePattern();
}


public interface IMarkTarget
{
    public void MarkTarget(int chanel, object source);

    public void UnMarkTarget(object source);

    public List<TargetMarkInfo> GetCurrentMarkInfos();

    public bool IsMarkByChannel(int channel);
}

[Serializable]
public class TargetMarkInfo
{
    public int channel;
    public object source;
}