using SpaceShip.UI;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class EquipmentRecipeConfigEvent : UnityEvent<EquipmentRecipeConfig> { }

	[CreateAssetMenu(
	    fileName = "EquipmentRecipeConfigVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "EquipmentRecipeConfig",
	    order = 120)]
	public class EquipmentRecipeConfigVariable : BaseVariable<EquipmentRecipeConfig, EquipmentRecipeConfigEvent>
	{
	}
}