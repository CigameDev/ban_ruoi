using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game02ToolEditor
{
    [CreateAssetMenu(fileName = "EnemyRankSettings", menuName = "Game02/EnemyRankSettings", order = 16)]
    public class EnemyRankSettings : ScriptableObject
    {
        public List<EnemyRankSetting> enemyRanks;
    }
}