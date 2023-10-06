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
    public int[] requredId;
    public int limit;
    public int unlockAt;
    public AbilityPiority piority;
    public string tag;
    public string nameCodeI2;
}

public enum AbilityPiority
{
    Low,
    Medium,
    High,
    Highest
}


[CreateAssetMenu(fileName = "ListAbilities", menuName = "Game02/ListAbilities", order = 1)]

[Serializable]
public class ListAbilities : ScriptableObject
{
    public List<AbilityItem> listAbilities;
}

[CreateAssetMenu(fileName = "ListExpConfig", menuName = "Game02/ListExpConfig", order = 2)] 

[Serializable]
public class ListExpConfig : ScriptableObject
{
    public List<ExpConfig> listExpConfig;
}

[Serializable]
public class ExpConfig
{
    public int level;
    public int wave;
    public float expReward;
}
