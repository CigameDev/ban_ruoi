using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EShortRevertBullet : UbhBullet
{
	public float returnTime;
	public float returnSpeed;
	public float startReturnTime = 0;
	public ParticleSystem particle;
	private Vector3 curvePointOffset;

	void Start()
	{

	}

	public override IEnumerator MoveCoroutine(float speed, float angle, float accelSpeed, float accelTurn, bool homing, Transform homingTarget, float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume, float pauseTime, float resumeTime, UbhUtil.AXIS axisMove)
	{
		base.transform.SetEulerAnglesZ(90 - angle);
		
        float selfTimeCount = startReturnTime;
		
		var bulletSpeed = speed;
		while (true)
		{
			if(selfTimeCount < returnTime)
            {
				bulletSpeed = returnSpeed;
			} else
            {
				bulletSpeed = speed;
			}
			base.transform.position += base.transform.up.normalized * bulletSpeed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
			yield return 0;
			selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
			if (pauseAndResume && pauseTime >= 0f && resumeTime > pauseTime)
			{
				for (; pauseTime <= selfTimeCount && selfTimeCount < resumeTime; selfTimeCount += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime)
				{
					yield return 0;
				}
			}
		}
	}
}
