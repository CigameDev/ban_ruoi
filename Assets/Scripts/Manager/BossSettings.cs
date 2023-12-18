using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BossSettings", menuName = "Game02/BossSettings", order = 1)]
public class BossSettings : ScriptableObject
{
    public List<BossData> listBosses;
}
