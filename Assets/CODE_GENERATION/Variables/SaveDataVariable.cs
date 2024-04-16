using Game02ToolEditor;
using UnityEngine;
using UnityEngine.Events;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Reflection;
using System.IO;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class SaveDataEvent : UnityEvent<SaveData> { }

	[CreateAssetMenu(
		fileName = "SaveDataVariable.asset",
		menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "ToolEditor/SaveData",
		order = 120)]
	public class SaveDataVariable : BaseVariable<SaveData, SaveDataEvent>
	{
		[Button]
		private void GetDataFromJson(TextAsset sourceFile)
		{
			var model = (SaveData)System.Activator.CreateInstance(typeof(SaveData), new object[] { });
			Debug.Log(sourceFile.text);
			//var d = JsonUtility.FromJson<SaveData>(sourceFile.text);
			JsonUtility.FromJsonOverwrite(sourceFile.text, Value);
			//Value = d;
			Debug.Log(JsonUtility.ToJson(model));
			Raise();
		}

		[Button]
		private void MergeDataFromJson(TextAsset sourceFile)
		{
			var model = (SaveData)System.Activator.CreateInstance(typeof(SaveData), new object[] { });
			Debug.Log(sourceFile.text);
			var d = JsonUtility.FromJson<SaveData>(sourceFile.text);
			List<FormationData> listFormationData = new();
			List<PathData> listPathsData = new();

			foreach (PathData path in d.savePaths.paths)
			{
				var pIndex = Value.savePaths.paths.FindIndex(p => p.id == path.id && p.name == path.name && p.groupName == path.groupName);
				if (pIndex < 0)
				{
					listPathsData.Add(path);
				}
			}

			foreach (FormationData formation in d.savedFormations.formations)
			{
				var fIndex = Value.savedFormations.formations.FindIndex(p => p.id == formation.id && p.name == formation.name && p.groupName == formation.groupName);
				if (fIndex < 0)
				{
					listFormationData.Add(formation);
				}
			}

			Value.savePaths.paths.AddRange(listPathsData);
			Value.savedFormations.formations.AddRange(listFormationData);
			if (d.savePaths.curId > Value.savePaths.curId) Value.savePaths.curId = d.savePaths.curId;
			if (d.savedFormations.curId > Value.savedFormations.curId) Value.savedFormations.curId = d.savedFormations.curId;
			Debug.Log(JsonUtility.ToJson(model));
			Raise();
		}

		[Button]
		private void FindDuplicateIds()
        {
			var pDuplicates = Value.savePaths.paths.GroupBy(x => x.id).Where(group => group.Count() > 1).Select(group => group.Key);

			if (pDuplicates.Any())
			{
                foreach (int path in pDuplicates)
                {
					Debug.Log($"Duplicate path id at {path}");
                }
			}

			var fDuplicates = Value.savedFormations.formations.GroupBy(x => x.id).Where(group => group.Count() > 1).Select(group => group.Key);

			if (fDuplicates.Any())
			{
				foreach (int formation in fDuplicates)
				{
					Debug.Log($"Duplicate path id at {formation}");
				}
			}
		}

		[Button]

		private void SaveToFile(string fileName)
        {
			JsonSerializerSettings settings = new JsonSerializerSettings();
			settings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
			settings.NullValueHandling = NullValueHandling.Ignore;
			settings.ContractResolver = new CustomContractResolver();
			string jsonData = JsonConvert.SerializeObject(Value, Formatting.Indented, settings);
			string path = Application.dataPath + "/Resources/" + fileName;
			FileStream fileStream = new FileStream(path, FileMode.Create);

			using (StreamWriter writer = new StreamWriter(fileStream))
			{
				writer.Write(jsonData);
			}
		}
	}

    
}