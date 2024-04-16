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
	public class MapsEvent : UnityEvent<Maps> { }

	[CreateAssetMenu(
	    fileName = "MapsVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "ToolEditor/Maps",
	    order = 126)]
	public class MapsVariable : BaseVariable<Maps, MapsEvent>
	{
		[Button]
		private void GetDataFromJson(TextAsset sourceFile)
		{
			var model = (Maps)System.Activator.CreateInstance(typeof(Maps), new object[] { });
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
			var model = (Maps)System.Activator.CreateInstance(typeof(Maps), new object[] { });
			Debug.Log(sourceFile.text);
			var d = JsonUtility.FromJson<Maps>(sourceFile.text);
			List<MapData> listMaps = new();

			foreach (MapData map in d.maps)
			{
				var pIndex = Value.maps.FindIndex(m => m.id == map.id);
				if (pIndex < 0)
				{
					listMaps.Add(map);
				}
			}

			Value.maps.AddRange(listMaps);
			if (d.curWaveId > Value.curWaveId) Value.curWaveId = d.curWaveId;
			if (d.curMapId > Value.curMapId) Value.curMapId = d.curMapId;
			Debug.Log(JsonUtility.ToJson(model));
			Raise();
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