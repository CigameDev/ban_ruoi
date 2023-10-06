using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[Serializable]
public class AbilityModel
{
  
}

[Serializable]

public class AbilityItem
{
    public int id;
    public string name;
    public string sprite;
    public string description;
    public int requredId;
    public int limit;
    public int unlockAt;
    public AbilityPiority piority;
    public string tag;
}

public enum AbilityPiority
{
    Low,
    Medium,
    High,
    Highest
}