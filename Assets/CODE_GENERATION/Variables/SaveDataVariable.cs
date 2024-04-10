using Game02ToolEditor;
using UnityEngine;
using UnityEngine.Events;
using Sirenix.OdinInspector;
using Sirenix.Serialization;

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
    }

    
}