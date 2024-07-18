using SpaceShip.UI;
using UnityEngine;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	[CreateAssetMenu(
	    fileName = "PopupInfoRewardsGameEvent.asset",
	    menuName = SOArchitecture_Utility.GAME_EVENT + "PopupInfoRewards",
	    order = 120)]
	public sealed class PopupInfoRewardsGameEvent : GameEventBase<PopupInfoRewards>
	{
	}
}