using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UbhShowcaseCtrl : MonoBehaviour
{
	[SerializeField]
	private GameObject _InitialPoolBulletPrefab;

	[SerializeField]
	private int _InitialPoolCount = 1000;

	[SerializeField]
	private GameObject[] _GoShotCtrlList;

	private Rect _RectArea = new Rect(0f, 0f, 0f, 0f);

	private int _NowIndex;

	private string _NowGoName;

	private void Start()
	{
		if (_InitialPoolBulletPrefab == null)
		{
			return;
		}
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < _InitialPoolCount; i++)
		{
			GameObject gameObject = UbhSingletonMonoBehavior<UbhObjectPool>.Instance.GetGameObject(_InitialPoolBulletPrefab, Vector3.zero, Quaternion.identity, forceInstantiate: true);
			if (gameObject == null)
			{
				break;
			}
			if (gameObject.GetComponent<UbhBullet>() == null)
			{
				gameObject.AddComponent<UbhBullet>();
			}
			list.Add(gameObject);
		}
		for (int j = 0; j < list.Count; j++)
		{
			UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(list[j]);
		}
		if (_GoShotCtrlList != null)
		{
			for (int k = 0; k < _GoShotCtrlList.Length; k++)
			{
				_GoShotCtrlList[k].SetActive(value: false);
			}
		}
		_NowIndex = -1;
		ChangeShot(toNext: true);
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
		_RectArea.x = 0f;
		_RectArea.y = 0f;
		_RectArea.width = Screen.width;
		_RectArea.height = Screen.height;
		GUILayout.BeginArea(_RectArea);
		float num = (float)Screen.width / 600f;
		float num2 = (float)Screen.height / 450f;
		float num3 = (Screen.height >= Screen.width) ? num : num2;
		GUIStyle none = GUIStyle.none;
		none.fontSize = (int)(22f * num3);
		none.normal.textColor = Color.white;
		none.alignment = TextAnchor.MiddleCenter;
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		GUILayout.Label("No." + (_NowIndex + 1).ToString() + " : " + _NowGoName, none, GUILayout.Width(Screen.width), GUILayout.Height((float)Screen.height * 0.15f));
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.FlexibleSpace();
		if (GUILayout.Button("<< PREV", GUILayout.Width((float)Screen.width / 4f), GUILayout.Height((float)Screen.height * 0.1f)))
		{
			ChangeShot(toNext: false);
		}
		GUILayout.FlexibleSpace();
		GUILayout.FlexibleSpace();
		if (GUILayout.Button("NEXT >>", GUILayout.Width((float)Screen.width / 4f), GUILayout.Height((float)Screen.height * 0.1f)))
		{
			ChangeShot(toNext: true);
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.FlexibleSpace();
		GUILayout.EndArea();
	}

	private void ChangeShot(bool toNext)
	{
		if (_GoShotCtrlList == null)
		{
			return;
		}
		StopAllCoroutines();
		if (0 <= _NowIndex && _NowIndex < _GoShotCtrlList.Length)
		{
			_GoShotCtrlList[_NowIndex].SetActive(value: false);
		}
		if (toNext)
		{
			_NowIndex = (int)Mathf.Repeat((float)_NowIndex + 1f, _GoShotCtrlList.Length);
		}
		else
		{
			_NowIndex--;
			if (_NowIndex < 0)
			{
				_NowIndex = _GoShotCtrlList.Length - 1;
			}
		}
		if (0 <= _NowIndex && _NowIndex < _GoShotCtrlList.Length)
		{
			_GoShotCtrlList[_NowIndex].SetActive(value: true);
			_NowGoName = _GoShotCtrlList[_NowIndex].name;
			StartCoroutine(StartShot());
		}
	}

	private IEnumerator StartShot()
	{
		float cntTimer = 0f;
		while (cntTimer < 1f)
		{
			cntTimer += UbhSingletonMonoBehavior<UbhTimer>.Instance.DeltaTime;
			yield return 0;
		}
		yield return 0;
		UbhShotCtrl shotCtrl = _GoShotCtrlList[_NowIndex].GetComponent<UbhShotCtrl>();
		if (shotCtrl != null)
		{
			shotCtrl.StartShotRoutine();
		}
	}
}
