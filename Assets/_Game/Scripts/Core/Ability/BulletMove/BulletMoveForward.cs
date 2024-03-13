using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class BulletMoveForward: BaseBulletMoveCtrl<BulletMoveForward>
	{
		[Header("negative mean infinity")]
		public float timeMove = 1;
		public float speedMove= 0;
		public float accelSpd= 0;
		public override bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing, Transform homingTarget,
			float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume, float pauseTime,
			float resumeTime, UbhUtil.AXIS axisMove)
		{
			if (speedMove  == 0)
			{
				speedMove = speed;
			}
			if (accelSpd  == 0)
			{
				accelSpd = accelSpeed;
			}
			bullet.StartCoroutine(MoveForward());
			return false;
		}

		private IEnumerator MoveForward()
		{
			if (timeMove == 0)
			{
				OnArrived();
				yield break;
			}

			float totalTime = 0;
			var moveSpd = speedMove;
			while (true)
			{
				
				bullet.transform.position += bullet.transform.up * moveSpd * Time.fixedDeltaTime;
				moveSpd += accelSpd * Time.fixedDeltaTime;
				totalTime += Time.fixedDeltaTime;
				yield return new WaitForFixedUpdate();
				if (timeMove>0 && timeMove <= totalTime)
				{
					OnArrived();
					yield break;
				}
			}
		}

		public override IBulletMoveCtrl Clone()
		{
			var clone = (BulletMoveForward)base.Clone();
			clone.timeMove = timeMove;
			return clone;
		}
	}
	
}