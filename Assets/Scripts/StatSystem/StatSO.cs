using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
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
    }
}
