using SpaceShip.Equipment;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class EquipmentUpgradeConfigEvent : UnityEvent<EquipmentUpgradeConfig> { }

	[CreateAssetMenu(
	    fileName = "EquipmentUpgradeConfigVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "EquipmentUpgradeConfig",
	    order = 120)]
	public class EquipmentUpgradeConfigVariable : BaseVariable<EquipmentUpgradeConfig, EquipmentUpgradeConfigEvent>
	{
	}
}