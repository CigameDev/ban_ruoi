using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class BulletBehaviorChangeMoveCtrl : BaseBulletBehavior<BulletBehaviorChangeMoveCtrl>
	{
		[SerializeReference]
		public IBulletMoveCtrl bulletMoveCtrl;

		private IBulletMoveCtrl _originMoveCtrl;
		protected override void OnActive()
		{
			_originMoveCtrl = _bullet.bulletMoveCtrl;
			_bullet.ChangeBulletMoveCtrl(bulletMoveCtrl?.Clone());
		}

		protected override void OnDeActive()
		{
			_bullet.bulletMoveCtrl = _originMoveCtrl;
		}

		public override IBulletBehavior Clone()
		{
			var clone = (BulletBehaviorChangeMoveCtrl)base.Clone();
			clone.bulletMoveCtrl = bulletMoveCtrl;
			return clone;
		}
	}
	
}