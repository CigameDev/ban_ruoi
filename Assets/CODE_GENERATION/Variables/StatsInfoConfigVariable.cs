using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	public class StatsInfoConfigEvent : UnityEvent<StatsInfoConfig> { }

	[CreateAssetMenu(
	    fileName = "StatsInfoConfigVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "StatsInfoConfig",
	    order = 120)]
	public class StatsInfoConfigVariable : BaseVariable<StatsInfoConfig, StatsInfoConfigEvent>
	{
	}
}