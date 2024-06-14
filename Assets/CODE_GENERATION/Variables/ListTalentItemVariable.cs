using SpaceShip.SO_Data;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class ListTalentItemEvent : UnityEvent<ListTalentItem> { }

	[CreateAssetMenu(
	    fileName = "ListTalentItemVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "SO/ListTalentItem",
	    order = 120)]
	public class ListTalentItemVariable : BaseVariable<ListTalentItem, ListTalentItemEvent>
	{
	}
}