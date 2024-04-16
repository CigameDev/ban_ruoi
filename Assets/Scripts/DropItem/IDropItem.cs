using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public interface IDropItemCondition
{
    public bool CheckCanDrop();

    public IDropItemCondition Clone();
}


[Serializable]
public class DropItemByWave : IDropItemCondition
{
    public List<int> waveCount;

    public bool CheckCanDrop()
    {
        throw new NotImplementedException();
    }

    public IDropItemCondition Clone()
    {
        return new DropItemByWave()
        {
            waveCount = waveCount,
        };
    }
}

