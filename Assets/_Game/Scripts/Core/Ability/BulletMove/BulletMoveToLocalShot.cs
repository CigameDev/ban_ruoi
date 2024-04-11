using System;
using System.Collections;
using System.Collections.Generic;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class BulletMoveToLocalShot : BaseBulletMoveCtrl<BulletMoveToLocalShot>
	{
		[ShowIf("@timeStayVar == null")]
		public float timeStay;
		public bool leaveOnArrived;
		private bool _isMoved;
		public FloatVariable timeStayVar;
		public override IBulletMoveCtrl Clone()
		{
			var clone = (BulletMoveToLocalShot)base.Clone();
			clone.timeStay = timeStay;
			clone.leaveOnArrived = leaveOnArrived;
			clone.timeStayVar = timeStayVar;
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
			bullet.transform.SetParentKeepScale(bullet.SourceShot.transform);
			onMoveBegin?.Invoke();
			var timeStayActual = timeStayVar != null ? timeStayVar.Value : timeStay;
			bullet.StartCoroutine(WaitTimeStay(timeStayActual));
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

		private IEnumerator WaitTimeStay(float timeStayActual)
		{
			if (timeStayActual <= 0)
			{
				OnArrived();
				yield break;
			}
			yield return new WaitForSeconds(timeStayActual);
			OnArrived();
		}

	}
	
}