using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;
using Sirenix.OdinInspector;
using Sirenix.Serialization;

[CreateAssetMenu(fileName = "ListExpConfig", menuName = "Game02/ListExpConfig", order = 2)]
[Serializable]
public class ListExpConfig : ScriptableObject
{
    [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "Label")]
    public List<ExpConfig> listExpConfig;

    [Button]
    private void DuplicateForNewLevel(int sourceLevel, int newLevel)
    {
        listExpConfig.RemoveAll(x => x.level == newLevel);
        var newData = listExpConfig.Where(x => x.level == sourceLevel)
            .Select(x => (ExpConfig)SerializationUtility.CreateCopy(x)).ToList();
        foreach (var d in newData)
        {
            d.level = newLevel;
        }

        listExpConfig.AddRange(newData);
        listExpConfig = listExpConfig.OrderBy(x => x.level).ThenBy(x => x.wave).ToList();
    }

    [Button]
    private void LoadFromDGDB()
    {
        var db_waveExpEntities = Bgdb_DB_WaveExp.FindEntities(entity => !string.IsNullOrEmpty(entity.Bgdb_name));
        listExpConfig.Clear();
        foreach(Bgdb_DB_WaveExp entity in db_waveExpEntities)
        {
            listExpConfig.Add(new ExpConfig(entity.Bgdb_level, entity.Bgdb_wave, entity.Bgdb_exp_reward));
        }
    }
}