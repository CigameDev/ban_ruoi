using SpaceShip.BG_Database;
using UnityEngine;
using UnityEngine.Events;

namespace ScriptableObjectArchitecture
{
    [System.Serializable]
	public class LevelRewardConfigEvent : UnityEvent<LevelRewardConfig> { }

	[CreateAssetMenu(
	    fileName = "LevelRewardConfigVariable.asset",
	    menuName = SOArchitecture_Utility.VARIABLE_SUBMENU + "SO/LevelRewardConfig",
	    order = 120)]
	public class LevelRewardConfigVariable : BaseVariable<LevelRewardConfig, LevelRewardConfigEvent>
	{
	}
}