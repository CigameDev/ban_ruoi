using UnityEngine;
using Random = UnityEngine.Random;

namespace SpaceShip.Core
{
	
	public class ConditionShooter: UbhBaseShot
	{
		[SerializeReference]
		public IFindTargetSelfActive lookingTarget;

		public float _betweenDelay = 0.5f;
		private float _lastTime = -1;
		public float rate = 0;

		private void OnEnable()
		{
			lookingTarget.Active(this);
			lookingTarget.RegisterOnTargetDetect(OnTargetDetect);
		}

		private void OnTargetDetect()
		{
			if (Random.Range(0f, 1f) <= rate)
			{
				if (_lastTime < 0 || (Time.time - _lastTime) >= _betweenDelay)
				{
					PerformShot();
				}
			}
		}

		private void PerformShot()
		{
			if (lookingTarget.GetTargetTransform(out var targetShot,transform))
			{
				UbhBullet bullet = GetBullet(transform.position, transform.rotation);
				if (bullet == null)
				{
					return;
				}

				_lastTime = Time.time;
                        
				ShotBullet(bullet, _BulletSpeed, 0);
				if (bullet.TryGetComponent<IReceiveTarget>(out var receiveTarget))
				{
					receiveTarget.SetTargetTransform(targetShot.GetComponent<ISupplyPosition>());
				}

				// bullet.SetDestroyDelay(timeDone);
			}
		}

		protected override void OnDisable()
		{
			lookingTarget.UnRegisterOnTargetDetect(OnTargetDetect);
			lookingTarget.DeActive();
			base.OnDisable();
		}

		public override void Shot()
	    {
	    }
		
	}
	
}