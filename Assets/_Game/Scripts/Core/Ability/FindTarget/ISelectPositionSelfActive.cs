using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
	
	public interface ISelectPositionSelfActive : ISelectPosition
	{
		public void Active(MonoBehaviour owner);
		public void DeActive();
		public void RegisterOnTargetDetect(UnityAction callback);
		public void UnRegisterOnTargetDetect(UnityAction callback);
	}
	
}