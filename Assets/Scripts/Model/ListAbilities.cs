using System.Collections.Generic;
using UnityEngine;
using System;

[CreateAssetMenu(fileName = "ListAbilities", menuName = "Game02/ListAbilities", order = 1)]

[Serializable]
public class ListAbilities : ScriptableObject
{
    public List<AbilityItem> listAbilities;
}