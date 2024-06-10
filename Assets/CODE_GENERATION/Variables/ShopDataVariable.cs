using SpaceShip.UI;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class ShopDataEvent : UnityEvent<ShopData> { }

	[CreateAssetMenu(
	    fileName = "ShopDataVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "ShopData",
	    order = 120)]
	public class ShopDataVariable : BaseVariable<ShopData, ShopDataEvent>
	{
	}
}