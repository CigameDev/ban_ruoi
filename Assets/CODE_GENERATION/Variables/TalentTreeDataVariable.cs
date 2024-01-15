using SpaceShip.Core;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class TalentTreeDataEvent : UnityEvent<TalentTreeData> { }

	[CreateAssetMenu(
	    fileName = "TalentTreeDataVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "TalentTreeData",
	    order = 120)]
	public class TalentTreeDataVariable : BaseVariable<TalentTreeData, TalentTreeDataEvent>
	{
	}
}