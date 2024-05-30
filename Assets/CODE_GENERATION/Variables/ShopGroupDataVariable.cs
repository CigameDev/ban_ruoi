using SpaceShip.UI;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class ShopGroupDataEvent : UnityEvent<ShopGroupData> { }

	[CreateAssetMenu(
	    fileName = "ShopGroupDataVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "ShopGroupData",
	    order = 120)]
	public class ShopGroupDataVariable : BaseVariable<ShopGroupData, ShopGroupDataEvent>
	{

	}
}