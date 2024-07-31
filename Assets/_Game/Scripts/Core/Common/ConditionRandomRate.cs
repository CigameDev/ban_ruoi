using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class ConditionRandomRate : ICondition
	{
		[MinValue(0f)]
		[MaxValue(1f)]
		public float rate;

		public void SetInfoCheck(object checkInfo)
		{
		}

		public bool IsMeetCondition()
		{
			return Random.Range(0f, 1f) <= rate;
		}

		public void RegisterListenConditionChanged(Action callback)
		{
		}

		public void UnRegisterConditionChanged(Action callback)
		{
		}
	}
	
}