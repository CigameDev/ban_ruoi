using System.Collections.Generic;
using UnityEngine;
using System;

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
    public float hpThreshHold;
    public int Weight;
    public GameObject prefab;
    public PhaseName phase;
}

[Serializable] 

public class EnemyData
{
    public int id;
    public string name;
    public GameObject prefab;
    public Sprite avatar;
    public bool isBoss;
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