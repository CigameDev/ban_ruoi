using SpaceShip.Core;
using UnityEngine;

namespace ScriptableObjectArchitecture
{
	[System.Serializable]
	[CreateAssetMenu(
	    fileName = "CommandAbilityActionGameEvent.asset",
	    menuName = SOArchitecture_Utility.GAME_EVENT + "CommandAbilityAction",
	    order = 120)]
	public sealed class CommandAbilityActionGameEvent : GameEventBase<CommandAbilityAction>
	{
	}
}