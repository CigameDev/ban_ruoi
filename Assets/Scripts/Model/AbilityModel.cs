using System.Collections.Generic;
using UnityEngine;
using System;
using Doozy.Runtime.Reactor.Reactions;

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

    public AbilitiParams abilityParams;

}
[Serializable]
public class AbilitiParams
{
    [Range(0f, 100f)] public float percentDamage; //15 16 17
    public float iceBlast;//16 1s
    [Range(0f, 100f)] public float damageIncrease;
    [Range(0f, 100f)] public float atkSpeedIncrease;
    [Range(0f, 100f)] public float critRateIncrease;
    [Range(0f, 100f)] public float critDamageIncrease;
    [Range(0f, 100f)] public float maxHpIncrease;
    [Range(0f, 100f)] public float recoverHP;
    [Range(0f, 100f)] public float recoverEnergy;
    public float countDown;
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

[Serializable] 
public class AnimEventModifyData
{
    public string animationName;
    public string eventName;
    public int key;
    [Range(0, 1)]
    public float fireAt;
}