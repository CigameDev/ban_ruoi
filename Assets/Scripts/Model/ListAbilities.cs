using System.Collections.Generic;
using UnityEngine;
using System;
using Sirenix.OdinInspector;

[CreateAssetMenu(fileName = "ListAbilities", menuName = "Game02/ListAbilities", order = 1)]
[Serializable]
public class ListAbilities :  BaseListGameData<AbilityItem>
{
    [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "Label")]
    public List<AbilityItem> listAbilities;


#if UNITY_EDITOR
protected override List<AbilityItem> Data => listAbilities;

#endif
}