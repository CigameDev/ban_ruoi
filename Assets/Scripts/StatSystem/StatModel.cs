using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class StatModel
{
}

[Serializable]
public class SingleStatData
{
    public StatType statType;
    public float baseValue;
    public float maxValue;
}

[Serializable]
public class BaseCharacterModel
{
    public StatModel StatConfig;
}

public enum StatType
{
    none = 1,
    damage = 10,
    armor = 15,
    damageReduce = 20,
    damageReceivedMultiplier = 21,
    hp = 29,
    maxHp = 30,
    atkSpeed = 35,
    atkSpeedSkill = 36, 
    damageSkillBonus = 38,
    moveSpeed = 40,
    bulletSpeed = 41,
    dodge = 50,
    criticalRate = 60,
    criticalDamage = 70,
    damageOverTime = 80,
    healthOnKill = 90,
    bodyScale = 100,
    freezeTime = 101,
    disarmTime = 102,
    skillCooldown = 129,
    skillBulletNumber = 130,
    penetration = 131,
    expBonus = 150,
    goldBonus = 151,
    dmgBoss = 160,
    dmgBossReduce = 161,
    healBonus= 170,
    healPackBonus = 171,
    dropRateHeal = 180,
    dropRateGold = 181,
    dropRateMissile = 182,
    dropRateEquip = 183,
    dropRateMaterial = 184,
    damageMissileDropItem = 185,
    all = 9999,
}

public enum ActionCanSub
{
    None,
    Spawned,
    Hit,
    Died,
    Destroy,
    Moving,
    Stopped,
    Attacking,
    OnRadiant,
    OnCorrosive,
    OnFrozen,
    OnShock
}