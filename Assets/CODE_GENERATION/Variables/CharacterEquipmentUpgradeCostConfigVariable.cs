using SpaceShip.Equipment;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class CharacterEquipmentUpgradeCostConfigEvent : UnityEvent<CharacterEquipmentUpgradeCostConfig> { }

	[CreateAssetMenu(
	    fileName = "CharacterEquipmentUpgradeCostConfigVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "CharacterEquipmentUpgradeCostConfig",
	    order = 120)]
	public class CharacterEquipmentUpgradeCostConfigVariable : BaseVariable<CharacterEquipmentUpgradeCostConfig, CharacterEquipmentUpgradeCostConfigEvent>
	{
	}
}