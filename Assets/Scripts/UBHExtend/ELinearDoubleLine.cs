using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ELinearDoubleLine : UbhBaseShot, ILinearConfig
{
	[Range(-360f, 360f)]
	public float _Angle = 180f;

	public float _BetweenDelay = 0.1f;

	public Transform targetTransform;

	public float maxOffset = 3f;

	public float stepOffset = 1f;

	private float offsetDir = 1f;

	private float curOffset;

	protected override void Awake()
	{
		base.Awake();
	}

	public override void Shot()
	{
		if (curOffset <= 0)
		{
			offsetDir = 1f;
		}

		if (curOffset >= maxOffset)
		{
			offsetDir = -1f;
		}

		curOffset += stepOffset * offsetDir;
		StartCoroutine(ShotCoroutine());
		
	}

	private IEnumerator ShotCoroutine()
	{
		if (_BulletNum <= 0 || _BulletSpeed <= 0f)
		{
			UnityEngine.Debug.LogWarning("Cannot shot because BulletNum or BulletSpeed is not set.");
		}
		else
		{
			if (_Shooting)
			{
				yield break;
			}
			_Shooting = true;
			
			Debug.Log($"step {curOffset}");
			for (int i = 0; i < _BulletNum; i++)
			{
				Vector3 bulletPosition = base.transform.position;
				if (i == 0)
				{
					bulletPosition += new Vector3(curOffset, 0, 0);
				}
				else if (i == 1)
				{
					bulletPosition += new Vector3(-1 * curOffset, 0, 0);
				}
				UbhBullet bullet = GetBullet(bulletPosition, base.transform.rotation);
				if (bullet == null)
				{
					break;
				}
				ShotBullet(bullet, _BulletSpeed, _Angle);
				AutoReleaseBulletGameObject(bullet.gameObject);
			}

			FinishedShot();

			if (bossAtkPartern != null && bossAtkPartern.offTime > 0)
			{
				yield return new WaitForSeconds(bossAtkPartern.offTime);
			}
			TriggerCallback();
		}
	}

	public void UpdateBetweenDelay(float value)
	{
		if (value > 0) _BetweenDelay = value;
	}

	public float TinhGoc(Vector2 vec2, Vector2 vec1)
	{
		Vector2 to = vec2 - vec1;
		float num = (!(vec2.y < vec1.y)) ? 1f : (-1f);
		return Vector2.Angle(Vector2.right, to) * num;
	}

	private float GetZangleFromTwoPosition(Vector3 fromTrans, Vector3 toTrans)
	{
		if (fromTrans == null || toTrans == null)
		{
			return 0f;
		}
		Vector3 position = toTrans;
		float x = position.x;
		Vector3 position2 = fromTrans;
		float y = x - position2.x;
		Vector3 position3 = toTrans;
		float y2 = position3.y;
		Vector3 position4 = fromTrans;
		float x2 = y2 - position4.y;
		float angle = Mathf.Atan2(y, x2) * 57.29578f;
		return 0f - UbhUtil.Get360Angle(angle);
	}

    public float GetBetweenDelay()
    {
        throw new System.NotImplementedException();
    }
}

