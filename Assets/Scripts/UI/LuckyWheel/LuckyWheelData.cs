using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class LuckyWheelData
{
    
}

[Serializable]
public class RewardItem:BaseGameData
{
    public string description;
    public int slotLimit;
    public float rewardChance;
    public Sprite icon;
    public int amountMin;
    public int amountMax;
}