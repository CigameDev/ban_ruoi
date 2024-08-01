using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using ZUnityIAP;
using Sirenix.OdinInspector;
using ScriptableObjectArchitecture;



namespace ScriptableObjectArchitecture
{
    [System.Serializable]
	public class ListIAPItemEvent : UnityEvent<ListIAPItem> { }

	[CreateAssetMenu(
	    fileName = "ListIAPItemVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "SO/ListIAPItem",
	    order = 120)]
	public class ListIAPItemVariable : BaseVariable<ListIAPItem, ListIAPItemEvent>
	{
		public List<string> nonConsumable;
		public List<string> consumable;

		
    }
}