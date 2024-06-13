using SpaceShip.Data;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class PlaneDataEvent : UnityEvent<PlaneData> { }

	[CreateAssetMenu(
	    fileName = "PlaneDataVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "PlaneData",
	    order = 120)]
	public class PlaneDataVariable : BaseVariable<PlaneData, PlaneDataEvent>
	{
	}
}