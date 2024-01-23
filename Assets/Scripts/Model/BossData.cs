using System.Collections.Generic;
using UnityEngine;
using System;
using Sirenix.Serialization;

[Serializable]
public class BossData:EnemyData
{
    public Vector3 moveAreaStart = new Vector3(-2.5f, 3f, 0);
    public Vector3 moveAreaEnd = new Vector3(2.5f, 0, 0);
    public float moveMin;
    public float moveMax;
    public float moveDuration = 1f;
    public float moveDelayMin = 0.5f;
    public float moveDelayMax = 2f;
    public List<BossAtkPartern> listAtkParterns;
    public List<BossPhase> listPhases;
    public float recoverHPMultiply = 0.5f;
    
}

[Serializable] 
public class BossAtkPartern
{
    public int id;
    public string parternName;
    public float offTime;
    public float hpThreshHold;
    public int Weight;
    public GameObject prefab;
    public PhaseName phase;
    public bool aming;
    public ShotCtrlSetting shotCtrlSetting;
    [Header("Summon Obj Stats")]
    [Range(0, 100)]
    public float hpMul;
    public float dmgMul;
    public bool disable;
    public bool IsEnable => !disable;
}

[Serializable] 

public class EnemyData : BaseGameData
{
#if UNITY_EDITOR
    public string Label => $"[{id} - {name}]";
#endif
    public GameObject prefab;
    public Sprite avatar;
    public bool isBoss;
    public int hp;
    public float damage;
    public StatSO stats;
    public EnemyType enemyType;
    public EnemyRank enemyRank;

    public EnemyData Clone(EnemyData newEnemy)
    {
        newEnemy.id = id;
        newEnemy.name = name;
        newEnemy.prefab = prefab;
        newEnemy.avatar = avatar;
        newEnemy.isBoss = isBoss;
        newEnemy.hp = hp;
        newEnemy.damage = damage;
        newEnemy.enemyType = enemyType;
        newEnemy.enemyRank = enemyRank;
        return newEnemy;
    }
}


public enum EnemyType
{
    undefined,
    Swarm,
    Single,
    Trap,
    Boss
}

public enum EnemyRank
{
    undefined,
    Normal,
    Elite,
    Champion,
    MiniBoss,
    Boss
}

[Serializable]

public class BossPhase
{
    public PhaseName phase;
    public float hpThreshold;
    public Sprite sprite;
}

[Serializable]

public enum PhaseName
{
    Phase1,
    Phase2,
    Phase3,
    Phase4,
    Phase5
}

[Serializable] 

public class ShotCtrlSetting
{
    public float delayAfterShot;
    public int bulletNumb;
    public float bulletSpeed;
    public int repeat;
    public float delayBetweenWave;
    public int wayNum;
    public float betweenAngle;
    public float shiftAngle;
    public float dmgMultiply;
    [Header("Missile")]
    public float missileSpeed;
    [Header("Laser")]
    public float aimTime;
    public float laserDuration;
    public float laserSweapSpeed;
    public float laserSweapStartAngle = -45;
    public float laserSweapEndAngle = 15;
}

[Serializable]

public class EnemyRankSetting
{
    public EnemyRank rank;
    public int sizeX;
    public int sizeY;
}

