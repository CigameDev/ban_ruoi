using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ILaserConfig 
{
    public void UpdateLaserDuration(float value);
    
    public float GetCurrentLaserDuration();
}
