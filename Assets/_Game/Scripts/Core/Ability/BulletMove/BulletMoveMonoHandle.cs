using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	[System.Serializable]
	public class BulletMoveMonoHandle : BaseBulletMoveCtrlTargetSupply<BulletMoveMonoHandle>
	{
		
		
		private IMonoHandleBulletMove _monoHandleBulletMove;
		public override bool OnStartMove(float speed, float angle, float accelSpeed, float accelTurn, bool homing, Transform homingTarget,
			float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume, float pauseTime,
			float resumeTime, UbhUtil.AXIS axisMove)
		{
			base.OnStartMove(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave, waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);
			_monoHandleBulletMove = bullet.GetComponent<IMonoHandleBulletMove>();
			if (_monoHandleBulletMove != null)
			{
				return _monoHandleBulletMove.OnStartMove(this,speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave, waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);
			}

			return true; //if no mono continue default bullet move
		}

		public override void OnTargetLost()
		{
			
		}
		
		
	}
	
}