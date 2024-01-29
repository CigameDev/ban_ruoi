using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "BossSettings", menuName = "Game02/BossSettings", order = 1)]
public class BossSettings : BaseListGameData<BossData>
{
    [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "Label")]
    public List<BossData> listBosses;
#if UNITY_EDITOR
    protected override List<BossData> Data => listBosses;
#endif
}
