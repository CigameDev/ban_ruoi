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
    [ES3NonSerializable]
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

    public List<AbilitiParams> abilitiParams;
    public List<StatModifier> statModifiers;
}



[Serializable]
public class AbilitiParams
{
    public AbilitiParamsKey key;
    public float valueAbilitiParams;
}


[Serializable]

public class SaveLevelData
{
    public float hp;
    public List<AbilityItem> listAbilities;
    public int mapId;
    public int waveId;
    public float exp;
    public float level;
    public float expRemain;
}


public enum WeaponEffect
{
    None,
    Radiant,
    Frozen,
    Corrosive,
    Shock,
    Burn,
    Slow
}

public enum WeaponType
{
    Undefined,
    Normal,
    Blast,
    Star,
    Meteor,
    Laser,
    Circle,
    Missile
}

public enum AbilityTags
{
    None,
    AttackPartern,
    PowerUp,
    Blast,
    Gather,
    BulletMod,
    Laser,
    Star,
    Guardian,
    Meteor,
    Stacking,
    ReactiveArmor,
    Missile,
    Circle,
    Special
}

public enum PlaneAttackPartern
{
    undefined,
    Spread,
    Focus,
    Twist,
    Parralel,
    Crossing,
    Gatling,
    Shotgun,
    Laser,
    Blade,
    Pong
}
public enum AbilitiParamsKey
{
    None,
    TimeImmortal,
    CountDown,
    PercentDamage,
    DamageIncrease,
    DamageReduce,
    AtkSpeedIncrease,
    CritRateIncrease,
    CritDamageIncrease,
    MaxHpIncrease,
    RecoverHP,
    RecoverEnergy,
    ExpIncrease,
    SpeedReduce,
    SizeReduce
}

[Serializable] 
public class AnimEventModifyData
{
    public string animationName;
    public string eventName;
    public int key;
    [Range(0, 1)]
    public float fireAt;
}