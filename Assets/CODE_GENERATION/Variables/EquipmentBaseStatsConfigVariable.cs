using SpaceShip.Equipment;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class EquipmentBaseStatsConfigEvent : UnityEvent<EquipmentBaseStatsConfig> { }

	[CreateAssetMenu(
	    fileName = "EquipmentBaseStatsConfigVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "EquipmentBaseStatsConfig",
	    order = 120)]
	public class EquipmentBaseStatsConfigVariable : BaseVariable<EquipmentBaseStatsConfig, EquipmentBaseStatsConfigEvent>
	{
	}
}