using System.Collections.Generic;
using UnityEngine;
using System;
using Sirenix.Serialization;

[Serializable]
public class BossData:EnemyData
{
    public float moveAreaWidth;
    public float moveAreaHeight;
    public Vector3 moveAreaStart = new Vector3(0, 2.5f, 0);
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
    public float duration;
    public float hpThreshHold;
    public int Weight;
    public GameObject prefab;
    public PhaseName phase;
    public bool aming;
    public ShotCtrlSetting shotCtrlSetting;
}

[Serializable] 

public class EnemyData
{
    public int id;
    public string name;
    public GameObject prefab;
    public Sprite avatar;
    public bool isBoss;
    public int hp;
    public float damage;
    public EnemyType enemyType;
    public EnemyRank enemyRank;
}

[Serializable]
public class TrapData
{
    public int idTrap;
    public string nameTrap;
    public GameObject prefabTrap;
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
    public float laserSweepSpeed;
}

[Serializable]

public class EnemyRankSetting
{
    public EnemyRank rank;
    public int sizeX;
    public int sizeY;
}

