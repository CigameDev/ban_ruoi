using System.Collections.Generic;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "ListExpConfig", menuName = "Game02/ListExpConfig", order = 2)]

[Serializable] 
public class ListExpConfig : ScriptableObject
{
    public List<ExpConfig> listExpConfig;
}

