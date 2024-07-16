using SpaceShip.Equipment;
using SpaceShip.UI;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class ItemRarityLevelUIConfigEvent : UnityEvent<ItemRarityLevelUIConfig> { }

	[CreateAssetMenu(
	    fileName = "ItemRarityLevelUIConfigVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "ItemRarityLevelUIConfig",
	    order = 120)]
	public class ItemRarityLevelUIConfigVariable : BaseVariable<ItemRarityLevelUIConfig, ItemRarityLevelUIConfigEvent>
	{
	}
}