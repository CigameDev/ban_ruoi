using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.Serialization;

namespace SpaceShip.UI
{
	[CreateAssetMenu]
	public class GameGlobalConfig : GlobalConfig<GameGlobalConfig>
	{
		public PlayerDataVariable playerDataVar;
	}
	
}