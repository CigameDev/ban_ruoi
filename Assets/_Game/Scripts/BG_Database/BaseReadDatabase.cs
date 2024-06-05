
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.BG_Database
{
		[System.Serializable]
		public abstract class BaseReadDatabase : SerializedScriptableObject
		{
			public abstract void LoadData(object receiveData);
		}
}