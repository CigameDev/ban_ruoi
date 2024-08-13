using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BansheeGz.BGDatabase;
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
	public class CharacterStatsReadDatabase : SerializedScriptableObject,IDatabaseLoad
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


						#if UNITY_EDITOR
						EditorUtility.SetDirty(statSo);
						#endif
					}
				}
			}
			#if UNITY_EDITOR
			AssetDatabase.SaveAssets();
			#endif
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
		
		
		#region insert to database

		public string folderSearch;
		[Button]
		private void FindAllStatsSoToList()
		{
			string searchFolder = string.IsNullOrWhiteSpace(folderSearch) ? "Asset" : folderSearch;
			Dirs(searchFolder,statSos);
		}
		public List<StatSO> statSos;
		private static void Dirs(string path, List<StatSO> result)
		{
#if UNITY_EDITOR
			var info = new DirectoryInfo(path);
			var fileInfo = info.GetFiles();
			foreach (var file in fileInfo)
			{
				if (file.Extension == ".asset")
				{
					string assetPath = file.FullName.Replace("\\","/");
					assetPath = assetPath.Replace(Application.dataPath, "Assets");
					var asset = AssetDatabase.LoadAssetAtPath<StatSO>(assetPath);
					if (asset != null)
					{
						result.Add(asset);
					}
				}
			}
       
			var dirInfo = info.GetDirectories();
			foreach (var subDir in dirInfo)
			{
				Dirs(subDir.FullName,result);
			}
#endif
		}
		[Button]
		private void UpdateToDatabase()
		{
			Dictionary<string, Bgdb_EntityStats> dictDataStats = new Dictionary<string, Bgdb_EntityStats>();
			var data = Bgdb_EntityStats.FindEntities(x => true);
			foreach (var d in data)
			{
				dictDataStats.Add(d.Bgdb_so_id,d);
			}

			foreach (var so in statSos)
			{
				Bgdb_EntityStats entityEdit = null;
				if (dictDataStats.ContainsKey(so.name))
				{
					entityEdit = dictDataStats[so.name];
				}
				else
				{
					entityEdit = Bgdb_EntityStats.NewEntity();
				}

				entityEdit.Bgdb_so_id = so.name;
				
				//stats modified
				entityEdit.Bgdb_stats_modified = string.Empty;
				if (so.statModifiers != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (var mod in so.statModifiers)
					{
						if (stringBuilder.Length != 0)
						{
							stringBuilder.Append("|");
						}

						stringBuilder.Append(BuildStringConfigMod(mod));
					}

					entityEdit.Bgdb_stats_modified = stringBuilder.ToString();
				}
				
				//custom stats
				entityEdit.Bgdb_stats_custom = string.Empty;
				if (so.optionValues != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (var mod in so.optionValues)
					{
						if (stringBuilder.Length != 0)
						{
							stringBuilder.Append("|");
						}

						stringBuilder.Append($"{mod.Key};{mod.Value}");
					}

					entityEdit.Bgdb_stats_custom = stringBuilder.ToString();
				}
			}
			
			
		}

		private string BuildStringConfigMod(StatModifier mod)
		{
			return $"{mod.statType.ToString()};{mod.Value};{mod.priority};{GetModTypeString(mod.Type)}";
		}

		private string GetModTypeString(StatModType modType)
		{
			switch (modType)
			{
				case StatModType.PercentMult: return "perMulti";
				case StatModType.PercentAdd: return "perAdd";
				case StatModType.Flat: return "flat";
				case StatModType.Fixed: return "fixed";
				default: return string.Empty;
			}
		}

		#endregion

		public List<string> GetFeatures()
		{
			return new List<string>()
			{
				"LoadEntityStats",
			};
		}

		public List<string> GetDesFeatures()
		{
			return new List<string>()
			{
				"LoadEntityStats",
			};
		}

		public void LoadDatabase(string feature)
		{
#if UNITY_EDITOR
			switch (feature)
			{
				case "LoadEntityStats":
					ReadDatabase();
					break;
				default:
					break;
			}
#endif
		}
	}
	
}