using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
	public interface IMoveCtrlNotifyArrived
	{
		void RegisterOnArrived(UnityAction unityAction);
		void UnRegisterOnArrived(UnityAction unityAction);
	}
}