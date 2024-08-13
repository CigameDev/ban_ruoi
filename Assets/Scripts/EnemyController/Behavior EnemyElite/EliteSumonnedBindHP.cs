using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EliteSumonnedBindHP : MonoBehaviour
{
    //[SerializeField] private StatSO baseStats;
    [SerializeField] private StatSOListKeyValue options;
    [SerializeField] private EnemyController enemyController;
    public string enemyName;
    public float initialPercent;

    public void UpdateEnemyData(string name) {
        var settings = GameServiceManager.Instance.s_ListEnemies;
        var enemyData = settings.enemies.Find(b => b.name == name);
        if (enemyData != null)
        {
            enemyController.EnemyData = enemyData;
        }
    }

    public void UpdateHPMax(StatSO baseStats)
    {
        if (options != null && options.optionValues.ContainsKey("summon_hp_multiply"))
        {
            initialPercent = float.Parse(options.optionValues["summon_hp_multiply"]);
        }
        if (baseStats == null) return;
        StatSO stats = (StatSO) Instantiate(baseStats);
        var baseHp = stats.listStats.Find(md => md.statType == StatType.maxHp);
        var hpMax = baseHp.baseValue * initialPercent;
        if (GameDatabase.Instance.ABTestEnabled)
        {
            hpMax *= GameDatabase.Instance.ABTestHpMul;
        }
        enemyController.SetHPMax(hpMax);
    }

}
