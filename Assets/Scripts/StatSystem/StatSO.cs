using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using UnityEngine;

[CreateAssetMenu(menuName = "Game02/StatManager/Stats")]
public class StatSO : SerializedScriptableObject
{
    public string nameCode;
    public int enemy_id;
    public SerializableIAlignmentProvider alignment;
    public List<SingleStatData> listStats;
    public List<ScriptableBuff> listBuffs;

    public List<StatModifier> statModifiers = new List<StatModifier>();

    public Dictionary<string, StatSOListKeyValue> skillOptions;

    public Dictionary<string, string> optionValues;

    public List<float> hpThresholds;
    [NonSerialized]
    public List<IBulletBehavior> bulletBehaviors;

    [Button]
    private void CheckBulletBehavior()
    {
        Debug.Log($"Number Bullet behavior current {bulletBehaviors?.Count ?? 0}");
    }
    public void AddBulletBehavior(IBulletBehavior bulletBehavior)
    {
        if (bulletBehaviors == null)
        {
            bulletBehaviors = new List<IBulletBehavior>();
        }
        bulletBehaviors.Add(bulletBehavior);
    }
    public void RemoveBulletBehavior(IBulletBehavior bulletBehavior)
    {
        bulletBehaviors?.RemoveAll(x => x == bulletBehavior);
    }

    [Button]
    public void LoadFromDGDB()
    {
        var entities = Bgdb_EnemySkillStats.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name) && entity.Bgdb_enemy_name == nameCode);
        foreach (Bgdb_EnemySkillStats entity in entities)
        {
            enemy_id = entity.Bgdb_enemy_id;
            foreach(KeyValuePair<string, StatSOListKeyValue> skill in skillOptions)
            {
                if(skill.Key == entity.Bgdb_skill_name)
                {
                    skill.Value.UpdateFromDb(entity);
                }
            }
        }
        LoadStats();
    }

    private void LoadStats()
    {
        var entities = Bgdb_Enemies.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
        foreach (Bgdb_Enemies entity in entities)
        {
            enemy_id = entity.Bgdb_enemy_id;
            if(nameCode == entity.Bgdb_name)
            {
                var dmgStat = listStats.Find(s => s.statType == StatType.damage);
                if (dmgStat != null) {
                    dmgStat.baseValue = entity.Bgdb_enemy_atk;
                }

                var hpStat = listStats.Find(s => s.statType == StatType.maxHp);
                if (hpStat != null)
                {
                    hpStat.baseValue = entity.Bgdb_enemy_hp;
                }
            }
        }
    }
}
