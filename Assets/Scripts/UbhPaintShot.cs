using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("UniBulletHell/Shot Pattern/Paint Shot")]
public class UbhPaintShot : UbhBaseShot
{
	private static readonly string[] SPLIT_VAL = new string[3]
	{
		"\n",
		"\r",
		"\r\n"
	};

	public TextAsset _PaintDataText;

	[Range(0f, 360f)]
	public float _PaintCenterAngle = 180f;

	[Range(0f, 360f)]
	public float _BetweenAngle = 3f;

	public float _NextLineDelay = 0.1f;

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
		if (_BulletSpeed <= 0f || _PaintDataText == null)
		{
			UnityEngine.Debug.LogWarning("Cannot shot because BulletSpeed or PaintDataText is not set.");
		}
		else
		{
			if (_Shooting)
			{
				yield break;
			}
			_Shooting = true;
			List<List<int>> paintData = LoadPaintData();
			float paintStartAngle = _PaintCenterAngle;
			if (0 < paintData.Count)
			{
				paintStartAngle -= ((paintData[0].Count % 2 != 0) ? (_BetweenAngle * Mathf.Floor((float)paintData[0].Count / 2f)) : (_BetweenAngle * (float)paintData[0].Count / 2f + _BetweenAngle / 2f));
			}
			for (int lineCnt = 0; lineCnt < paintData.Count; lineCnt++)
			{
				List<int> line = paintData[lineCnt];
				if (0 < lineCnt && 0f < _NextLineDelay)
				{
					yield return StartCoroutine(UbhUtil.WaitForSeconds(_NextLineDelay));
				}
				for (int i = 0; i < line.Count; i++)
				{
					if (line[i] == 1)
					{
						UbhBullet bullet = GetBullet(base.transform.position, base.transform.rotation);
						if (bullet == null)
						{
							break;
						}
						float angle = paintStartAngle + _BetweenAngle * (float)i;
						ShotBullet(bullet, _BulletSpeed, angle);
						AutoReleaseBulletGameObject(bullet.gameObject);
					}
				}
			}
			FinishedShot();
		}
	}

	private List<List<int>> LoadPaintData()
	{
		List<List<int>> list = new List<List<int>>();
		if (string.IsNullOrEmpty(_PaintDataText.text))
		{
			UnityEngine.Debug.LogWarning("Cannot load paint data because PaintDataText file is empty.");
			return list;
		}
		string[] array = _PaintDataText.text.Split(SPLIT_VAL, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].StartsWith("#"))
			{
				list.Add(new List<int>());
				for (int j = 0; j < array[i].Length; j++)
				{
					list[list.Count - 1].Add((array[i][j] == '*') ? 1 : 0);
				}
			}
		}
		list.Reverse();
		return list;
	}
}
