using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class ModifiedShotBulletNum : BaseModifiedShotParam<ModifiedShotBulletNum>
	{
		public ValueModified valueModified;
		private int _originValue;

		public override void DoModified(UbhBaseShot shot)
		{
			var cbn = shot as IChangeBulletNumber;
			if(cbn == null) return;
			int newValue = (int)valueModified.GetValue(cbn.GetCurrentBulletNum());
			_originValue = cbn.GetCurrentBulletNum();
			cbn.UpdateBulletNum(newValue);
		}

		public override void UnDoModified(UbhBaseShot shot)
		{
			var cbn = shot as IChangeBulletNumber;
			if(cbn == null) return;
			cbn.UpdateBulletNum(_originValue);
		}

		public override IModifiedShotParam Clone()
		{
			var clone = (ModifiedShotBulletNum)base.Clone();
			clone.valueModified = valueModified;
			return clone;
		}
	}
	
}