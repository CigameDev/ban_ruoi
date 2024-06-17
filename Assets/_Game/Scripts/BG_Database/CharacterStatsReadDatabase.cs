using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using UnityEditor;
using UnityEngine;

namespace SpaceShip.BG_Database
{
	
	[CreateAssetMenu(
		fileName = "CharacterStatsReadDatabase.asset",
		menuName = "Database Load Data Handler/CharacterStatsReadDatabase",
		order = 120)]
	[System.Serializable]
	public class CharacterStatsReadDatabase : SerializedScriptableObject
	{
		public Dictionary<string, StatType> mappingKeyAndStatType;
		[Button]
		private void ReadDatabase()
		{
			Dictionary<string, Bgdb_EntityStats> dictDataStats = new Dictionary<string, Bgdb_EntityStats>();
			var data = Bgdb_EntityStats.FindEntities(x => x.Bgdb_isSync);
			if (data.Count == 0)
			{
				Debug.Log("No Stats Data for Load");
				return;
			}
			foreach (var d in data)
			{
				dictDataStats.Add(d.Bgdb_so_id,d);
			}
			var allObjects = Resources.FindObjectsOfTypeAll<StatSO>();
        
			if (allObjects.Length == 0)
			{
				Debug.Log("No ScriptableObjects of type found in the project.");
			}
			else
			{
				foreach (var statSo in allObjects)
				{
					if (dictDataStats.ContainsKey(statSo.name))
					{
						Debug.Log($"Start Load Data into {statSo.name}");
						
						var entityStats = dictDataStats[statSo.name];
						
						// stats modified field
						var modConfigs = entityStats.Bgdb_stats_modified;
						statSo.statModifiers.Clear();
						if (!string.IsNullOrWhiteSpace(modConfigs))
						{
							foreach (var m in modConfigs.Split("|"))
							{
								var keyStat = GetKeyFromConfig(m);
								var stat = StatType.none;
								if (!mappingKeyAndStatType.TryGetValue(keyStat, out stat))
								{
									if(!Enum.TryParse(keyStat,out stat))
									{
										Debug.LogError($"Unknown stat {keyStat}");
										continue;
									}
								}

								var newMod = BuildModStatFromConfig(stat,m);
								if (newMod != null)
								{
									statSo.statModifiers.Add(newMod);
								}
							}
						}
						
						//read custom stats
						var customStatsConfig = entityStats.Bgdb_stats_custom;
						statSo.optionValues = new Dictionary<string, string>();
						if (!string.IsNullOrWhiteSpace(customStatsConfig))
						{
							foreach (var m in customStatsConfig.Split("|"))
							{
								var kAndV = m.Split(";");
								var k = kAndV[0];
								var v = kAndV.Length>=2 ? kAndV[1] : string.Empty;
								statSo.optionValues.Add(k,v);
							}
						}
						
						
						
						EditorUtility.SetDirty(statSo);
					}
				}
			}
			AssetDatabase.SaveAssets();
		}

		private StatModifier BuildModStatFromConfig(StatType stat, string s)
		{
			var configs = s.Split(";");
			var modType = StatModType.PercentMult;
			switch (configs.Length > 2 ? configs[2] : string.Empty)
			{
				case "flat":
					modType = StatModType.Flat;
					break;
				case "fixed":
					modType = StatModType.Fixed;
					break;
				case "perMulti":
					modType = StatModType.PercentMult;
					break;
				case "perAdd":
					modType = StatModType.PercentAdd;
					break;
				default:
					modType = StatModType.PercentMult;
					break;
			}

			var newMod = new StatModifier(
				Convert.ToSingle(configs[1]),
				modType,
				stat,
				null
			);

			if (configs.Length > 3)
			{
				newMod.priority = Convert.ToInt32(configs[3]);
			}

			return newMod;
		}

		private string GetKeyFromConfig(string s)
		{
			if (string.IsNullOrWhiteSpace(s)) return string.Empty;
			return s.Split(';')[0];
		}

	}
	
}