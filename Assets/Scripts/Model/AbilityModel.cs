using System.Collections.Generic;
using UnityEngine;
using System;

public enum AbilityPiority
{
    Low,
    Medium,
    High,
    Highest
}

[Serializable]
public class ExpConfig
{
    public int level;
    public int wave;
    public float expReward;
}


[Serializable]

public class AbilityItem
{
    public int id;
    public string name;
    public string sprite;
    public Sprite imageSprite;
    public string description;
    public int[] requiredId;
    public int limit;
    public int unlockAt;
    public AbilityPiority piority;
    public string tag;
    public AbilityTags abilityTag;
    public string nameCodeI2;
    public PlaneAttackPartern atkPartern;
}
