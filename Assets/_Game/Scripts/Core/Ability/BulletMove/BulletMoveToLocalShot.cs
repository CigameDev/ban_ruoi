using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class BulletMoveToLocalShot : BaseBulletMoveCtrl<BulletMoveToLocalShot>
	{
		public float timeStay;
		public bool leaveOnArrived;
		private bool _isMoved;
		public override IBulletMoveCtrl Clone()
		{
			var clone = (BulletMoveToLocalShot)base.Clone();
			clone.timeStay = timeStay;
			clone.leaveOnArrived = leaveOnArrived;
			return clone;
		}

		public override bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing, Transform homingTarget,
			float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume, float pauseTime,
			float resumeTime, UbhUtil.AXIS axisMove)
		{
			// base.OnStartMove(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave, waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);
			_isMoved = true;
			onStartMove?.Invoke();
			bullet.SourceShot.OnEndLife += OnShotEndLife;
			bullet.transform.SetParent(bullet.SourceShot.transform);
			// bullet.transform.localScale = Vector3.one;
			onMoveBegin?.Invoke();
			bullet.StartCoroutine(WaitTimeStay());
			return false;
		}

		private void OnShotEndLife()
		{
			bullet.SourceShot.OnEndLife -= OnShotEndLife;
			// bullet.transform.SetParent(null);
			bullet.Recycle();
		}

		public override void OnDisable()
		{
			if(!_isMoved) return;
			_isMoved = false;
			bullet.SourceShot.OnEndLife -= OnShotEndLife;
			// bullet.transform.SetParent(null);
			bullet.Recycle();
			base.OnDisable();
		}

		public override void OnArrived()
		{
			bullet.SourceShot.OnEndLife -= OnShotEndLife;
			if (leaveOnArrived)
			{
				bullet.transform.SetParent(null);
			}
			base.OnArrived();
		}

		private IEnumerator WaitTimeStay()
		{
			if (timeStay <= 0)
			{
				OnArrived();
				yield break;
			}
			yield return new WaitForSeconds(timeStay);
			OnArrived();
		}

	}
	
}