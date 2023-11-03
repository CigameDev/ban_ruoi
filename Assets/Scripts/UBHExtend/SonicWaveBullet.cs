using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SonicWaveBullet : UbhBullet
{
	public float totalTime;
	public float endScale;
	public ParticleSystem particle;
	private Vector3 curvePointOffset;
	private float startScale;
	private Vector3 baseLocalScale;

	void Awake()
	{
		baseLocalScale = base.transform.localScale;
		Debug.Log($"baseLocalScale {baseLocalScale}");
	}

	public override IEnumerator MoveCoroutine(float speed, float angle, float accelSpeed, float accelTurn, bool homing, Transform homingTarget, float homingAngleSpeed, bool wave, float waveSpeed, float waveRangeSize, bool pauseAndResume, float pauseTime, float resumeTime, UbhUtil.AXIS axisMove)
	{
		base.transform.SetEulerAnglesZ(angle);

		float selfTimeCount = 0;

		var bulletSpeed = speed;
		var baseScale = 1f;
		startScale = 1f;
		base.transform.localScale = baseLocalScale;
		while (true)
		{
			if (selfTimeCount < totalTime)
			{
				baseScale += (endScale - startScale) * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime / totalTime;
				base.transform.localScale = baseLocalScale*baseScale;
				
			}
			
			base.transform.position += base.transform.up.normalized * speed * UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
			
			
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