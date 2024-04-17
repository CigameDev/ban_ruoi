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
	public class WavesEvent : UnityEvent<Waves> { }

	[CreateAssetMenu(
	    fileName = "WavesVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "ToolEditor/Waves",
	    order = 127)]
	public class WavesVariable : BaseVariable<Waves, WavesEvent>
	{
		[Button]
		private void GetDataFromJson(TextAsset sourceFile)
		{
			var model = (Waves)System.Activator.CreateInstance(typeof(Waves), new object[] { });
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
			var model = (Waves)System.Activator.CreateInstance(typeof(Waves), new object[] { });
			Debug.Log(sourceFile.text);
			var d = JsonUtility.FromJson<Waves>(sourceFile.text);
			List<WaveData> listWaves = new();

			foreach (WaveData wave in d.waveDatas)
			{
				var pIndex = Value.waveDatas.FindIndex(w => w.id.Equals(wave));
				if (pIndex < 0)
				{
					listWaves.Add(wave);
				}
			}

			Value.waveDatas.AddRange(listWaves);
			Debug.Log(JsonUtility.ToJson(model));
			Raise();
		}

		[Button]
		private void FindDuplicateIds()
		{
			var wDuplicates = Value.waveDatas.GroupBy(x => x.id).Where(group => group.Count() > 1).Select(group => group.Key);

			if (wDuplicates.Any())
			{
				foreach (int wave in wDuplicates)
				{
					Debug.Log($"Duplicate wave id at {wave}");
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