using System.Collections;
using System.Collections.Generic;
using Game02ToolEditor;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.SO_Data
{
	
	public abstract class DataSO<T> : ScriptableObject
	{
		public T data;
		public string file = "wave.json";
		
		
		[Button]
		public void Load()
		{
			var db = new JsonDB(file);
			data = db.Load(data);
		}

		[Button]
		public void Save()
		{
			var db = new JsonDB(file);
			db.Save(data);
		}
	}
	
}