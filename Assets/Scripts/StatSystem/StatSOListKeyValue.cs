using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "Game02/StatManager/StatsListKeyValue")]
public class StatSOListKeyValue : SerializedScriptableObject
{
    public Dictionary<string, string> optionValues;

    public void UpdateFromDb(Bgdb_EnemySkillStats stats)
    {
        var options = stats.Bgdb_skill_options;
        optionValues["skill_dmg"] = stats.Bgdb_skill_dmg.ToString();
        optionValues["skill_cd"] = stats.Bgdb_skill_cd.ToString();
        optionValues["skill_offtime"] = stats.Bgdb_skill_offtime.ToString();
        optionValues["skill_bullet_numb"] = stats.Bgdb_skill_bullet_numb.ToString();
        optionValues["skill_number_shop"] = stats.Bgdb_skill_number_shot.ToString();
        optionValues["skill_shop_interval"] = stats.Bgdb_skill_shot_interval.ToString();
        foreach(string option in options)
        {
            var opts = option.Split(":");
            optionValues[opts[0]] = opts[1];
        }
    }

    public float GetFloatValue(string key)
    {
        var f = 0f;
        if (optionValues.ContainsKey(key))
        {
            f = float.Parse(optionValues[key]);
        }
        return f;
    }
}
