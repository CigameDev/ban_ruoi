using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class StatModel
{
    
}

public enum StatType
{
    none = 1,
    damage = 10,
    damageReduce = 20,
    maxHp = 30,
    moveSpeed = 40,
    dodge = 50,
    criticalRate = 60,
    criticalDamage = 70
}