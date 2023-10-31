using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class BossData
{
    public float moveAreaWidth;
    public float moveAreaHeight;
    public Vector3 moveAreaCenter = new Vector3(0, 2.5f, 0);
    public float moveMin;
    public float moveMax;
    public float moveDuration = 1f;
    public List<BossAtkPartern> listAtkParterns;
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
}