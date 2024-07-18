using SpaceShip.Equipment;
using SpaceShip.UI;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class EquipmentInfoUIEvent : UnityEvent<EquipmentInfoUI> { }

	[CreateAssetMenu(
	    fileName = "EquipmentInfoUIVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "EquipmentInfoUI",
	    order = 120)]
	public class EquipmentInfoUIVariable : BaseVariable<EquipmentInfoUI, EquipmentInfoUIEvent>
	{
	}
}