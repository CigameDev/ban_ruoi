using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("UniBulletHell/Shot Pattern/Random Shot")]
public class UbhRandomShot : UbhBaseShot
{
	[Range(0f, 360f)]
	public float _RandomCenterAngle = 180f;

	[Range(0f, 360f)]
	public float _RandomRangeSize = 360f;

	public float _RandomSpeedMin = 1f;

	public float _RandomSpeedMax = 3f;

	public float _RandomDelayMin = 0.01f;

	public float _RandomDelayMax = 0.1f;

	public bool _EvenlyDistribute = true;

	protected override void Awake()
	{
		base.Awake();
	}

	public override void Shot()
	{
		StartCoroutine(ShotCoroutine());
	}

	private IEnumerator ShotCoroutine()
	{
		if (_BulletNum <= 0 || _RandomSpeedMin <= 0f || _RandomSpeedMax <= 0f)
		{
			UnityEngine.Debug.LogWarning("Cannot shot because BulletNum or RandomSpeedMin or RandomSpeedMax is not set.");
		}
		else
		{
			if (_Shooting)
			{
				yield break;
			}
			_Shooting = true;
			List<int> numList = new List<int>();
			for (int i = 0; i < _BulletNum; i++)
			{
				numList.Add(i);
			}
			while (0 < numList.Count)
			{
				int index = Random.Range(0, numList.Count);
				UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation);
				if (bullet == null)
				{
					break;
				}
				float bulletSpeed = Random.Range(_RandomSpeedMin, _RandomSpeedMax);
				float minAngle = _RandomCenterAngle - _RandomRangeSize / 2f;
				float maxAngle = _RandomCenterAngle + _RandomRangeSize / 2f;
				float angle;
				if (_EvenlyDistribute)
				{
					float num = Mathf.Floor((float)_BulletNum / 4f);
					float num2 = Mathf.Floor((float)numList[index] / num);
					float num3 = Mathf.Abs(maxAngle - minAngle) / 4f;
					angle = Random.Range(minAngle + num3 * num2, minAngle + num3 * (num2 + 1f));
				}
				else
				{
					angle = Random.Range(minAngle, maxAngle);
				}
				ShotBullet(bullet, bulletSpeed, angle);
				AutoReleaseBulletGameObject(bullet.gameObject);
				numList.RemoveAt(index);
				if (0 < numList.Count && 0f <= _RandomDelayMin && 0f < _RandomDelayMax)
				{
					float waitTime = Random.Range(_RandomDelayMin, _RandomDelayMax);
					yield return StartCoroutine(UbhUtil.WaitForSeconds(waitTime));
				}
			}
			FinishedShot();
		}
	}
}
