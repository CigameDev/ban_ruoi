using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class BulletDamageCircle : BaseBulletDamageCtrl<BulletDamageCircle>
	{
		public float radiusThickness;
		private CircleCollider2D _bulletCollider;
		public override void OnActive(UbhBullet ubhBullet)
		{
			base.OnActive(ubhBullet);
			_bulletCollider = ubhBullet.colliderDamage as CircleCollider2D;
		}

		public override bool IsCanHit(IBulletTarget damageCollider)
		{
			if (_bulletCollider == null) return true;
			float radius = _bulletCollider.radius * _bullet.transform.lossyScale.x;
			float minDistance = Mathf.Max(0, radius - radiusThickness);
			float maxDistance = radius;
			float distanceToCenter = (((MonoBehaviour)damageCollider).transform.position - _bullet.transform.position).magnitude;
			// Debug.Log($"BulletDamageCircle Hit Check radiusMin:{minDistance} radiusMax:{maxDistance} distance:{distanceToCenter}");
			if (distanceToCenter >= minDistance 
			    // && distanceToCenter <= maxDistance //if trigger should already meet condition
			    )
			{
				// Debug.Log("BulletDamageCircle Hit");
				return true;
			}
			// Debug.Log("BulletDamageCircle Hit Not");
			return false;
		}

		public override IBulletDamageCtrl Clone()
		{
			var clone =  (BulletDamageCircle)base.Clone();
			clone.radiusThickness = radiusThickness;
			return clone;
		}
	}
	
}