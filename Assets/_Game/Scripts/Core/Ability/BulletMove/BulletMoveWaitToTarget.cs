using System.Collections;
using DG.Tweening;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class BulletMoveWaitToTarget : BaseBulletMoveCtrlTargetSupply<BulletMoveWaitToTarget>
	{
		private Vector3 _lastPos;

		public override bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing, Transform homingTarget,
			float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume, float pauseTime,
			float resumeTime, UbhUtil.AXIS axisMove)
		{
			
			bullet.StartCoroutine(WaitForArrived());
			base.OnStartMove(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave, waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);
			
			return true;
		}


		protected override void StartMove()
		{
			onStartMove?.Invoke();
		}

		public override void OnTargetLost()
		{
			OnArrived();
		}

		private IEnumerator WaitForArrived()
		{
			_lastPos =  bullet.transform.position;
			while (true)
			{
				// Debug.DrawLine(transform.position, target, Color.green, Time.deltaTime);
				float distance = Vector3.SqrMagnitude(bullet.transform.position - _supplyPosition.GetPosition());
				if (distance <= 0.1f)
				{
					OnArrived();
					yield break;
				}

				_lastPos = bullet.transform.position;

				yield return new WaitForFixedUpdate();
			}
		}

	}
	
}