using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MEC;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class BulletMoveToTarget : BaseBulletMoveCtrlTargetSupply<BulletMoveToTarget>
	{

		public Ease easeMove;
		public float durationMove = 1f;
		public float rotateSpeed = 30;
		public Vector3 endMoveRotation = new Vector3(0,0,0);
		
		public override bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing, Transform homingTarget,
			float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume, float pauseTime,
			float resumeTime, UbhUtil.AXIS axisMove)
		{
			
			base.OnStartMove(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave, waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);
			// CancelOriginBulletMove();
			bullet.transform.DORotate(endMoveRotation, durationMove).SetEase(easeMove);
			bullet.transform.DOMove(SupplyPosition.GetPosition(), durationMove).SetEase(easeMove).OnComplete(() =>
			{
				OnArrived();
			});
			return false;
		}

		public override IBulletMoveCtrl Clone()
		{
			var clone = (BulletMoveToTarget) base.Clone();
			clone.easeMove = easeMove;
			clone.durationMove = durationMove;
			clone.rotateSpeed = rotateSpeed;
			clone.endMoveRotation = endMoveRotation;
			return clone;
		}

		protected override void OnTargetLost()
		{
			
		}
	}
	
}