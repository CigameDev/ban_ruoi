using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public interface IBaseUseItemController
	{
		bool IsActive { get; set; }
		string ID { get; }
		GameObject InstanceObject { get; set; }
		BaseItem MainItem { get; set; }

		SlotInventory SlotInventory { get; set; }
		bool NeedUpdate();
		bool isComplete();
		bool isSingleton();
		void OnStart();
		void OnDestroy();
		void UpdateController();
		void RefreshData();
		IBaseUseItemController Clone();

	}
	
}