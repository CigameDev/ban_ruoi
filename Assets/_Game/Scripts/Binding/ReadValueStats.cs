using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Postica.BindingSystem;
using UnityEngine;

namespace SpaceShip.Binding
{
	
	[System.Serializable]
	public class ReadValueStats : IConverter<Dictionary<int,CharacterStat>,float>
	{
		public StatType targetType;
		public float Convert(Dictionary<int, CharacterStat> value)
		{
			if (value != null && value.Keys.Contains((int)targetType))
			{
				return value[(int)targetType].Value;
			}

			return 0;
		}

		public object Convert(object value)
		{
			return Convert(value as Dictionary<int, CharacterStat>);
		}

		public string Id => "Read Char Stat";
		public string Description => "Read Char Stat";
		public bool IsSafe => false;
	}
	
}