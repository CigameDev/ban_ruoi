using SpaceShip.Equipment;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class CharacterEquipmentRarityIncreaseConfigEvent : UnityEvent<CharacterEquipmentRarityIncreaseConfig> { }

	[CreateAssetMenu(
	    fileName = "CharacterEquipmentRarityIncreaseConfigVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "CharacterEquipmentRarityIncreaseConfig",
	    order = 120)]
	public class CharacterEquipmentRarityIncreaseConfigVariable : BaseVariable<CharacterEquipmentRarityIncreaseConfig, CharacterEquipmentRarityIncreaseConfigEvent>
	{
	}
}