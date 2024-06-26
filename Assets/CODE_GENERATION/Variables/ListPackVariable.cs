using SpaceShip.UI;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class ListPackEvent : UnityEvent<ListPack> { }

	[CreateAssetMenu(
	    fileName = "ListPackVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "SO/ListPack",
	    order = 120)]
	public class ListPackVariable : BaseVariable<ListPack, ListPackEvent>
	{
	}
}