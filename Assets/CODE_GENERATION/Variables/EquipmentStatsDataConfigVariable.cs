using SpaceShip.Equipment;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class EquipmentStatsDataConfigEvent : UnityEvent<EquipmentStatsDataConfig> { }

	[CreateAssetMenu(
	    fileName = "EquipmentStatsDataConfigVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "EquipmentStatsDataConfig",
	    order = 120)]
	public class EquipmentStatsDataConfigVariable : BaseVariable<EquipmentStatsDataConfig, EquipmentStatsDataConfigEvent>
	{
	}
}