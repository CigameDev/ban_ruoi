using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
    public class MissileProjectileCustom : MissileProjectile
    {
        // Start is called before the first frame update
        // void Start()
        // {
        //     //use to hide base.Start() apply setting   
        // }

        public override IEnumerator MoveCoroutine(float speed, float angle, float accelSpeed, float accelTurn, bool homing,
            Transform homingTarget, float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize,
            bool pauseAndResume, float pauseTime, float resumeTime, UbhUtil.AXIS axisMove)
        {
            return base.MoveCoroutine(speed, angle, accelSpeed, accelTurn, homing, homingTarget, homingAngleSpeed, wave, waveSpeed, waveRangeSize, pauseAndResume, pauseTime, resumeTime, axisMove);
        }
    }
}