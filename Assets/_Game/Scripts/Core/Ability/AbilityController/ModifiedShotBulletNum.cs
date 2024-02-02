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
			int newValue = (int)valueModified.GetValue(shot._BulletNum);
			_originValue = shot._BulletNum;
			if (shot is ISpreadConfig spreadConfig)
			{
				spreadConfig.UpdateWayNum(newValue,true);
			}
			else
			{
				shot._BulletNum = newValue;
			}
            
		}

		public override void UnDoModified(UbhBaseShot shot)
		{
			if (shot is ISpreadConfig spreadConfig)
			{
				spreadConfig.UpdateWayNum(_originValue,true);
			}
			else
			{
				shot._BulletNum = _originValue;
			}
		}

		public override IModifiedShotParam Clone()
		{
			var clone = (ModifiedShotBulletNum)base.Clone();
			clone.valueModified = valueModified;
			return clone;
		}
	}
	
}