using UnityEngine;
using UnityEngine.UI;

public class UbhDebugInfo : UbhMonoBehaviour
{
	private const float INTERVAL_SEC = 1f;

	[SerializeField]
	private Text _FpsGUIText;

	[SerializeField]
	private Text _BulletNumGUIText;

	private UbhObjectPool objectPool;

	private float _LastUpdateTime;

	private int _Frame;

	private void Start()
	{
		if (!Debug.isDebugBuild)
		{
			base.gameObject.SetActive(value: false);
		}
		else
		{
			_LastUpdateTime = Time.realtimeSinceStartup;
		}
	}

	private void Update()
	{
		if (_FpsGUIText == null || _BulletNumGUIText == null)
		{
			return;
		}
		_Frame++;
		float num = Time.realtimeSinceStartup - _LastUpdateTime;
		if (1f <= num)
		{
			float num2 = (float)_Frame / num;
			_FpsGUIText.text = "FPS : " + ((int)num2).ToString();
			_LastUpdateTime = Time.realtimeSinceStartup;
			_Frame = 0;
			if (objectPool == null)
			{
				objectPool = Object.FindObjectOfType<UbhObjectPool>();
			}
			if (objectPool != null)
			{
				int activePooledObjectCount = objectPool.GetActivePooledObjectCount();
				_BulletNumGUIText.text = "Bullet Num : " + activePooledObjectCount.ToString();
			}
		}
	}
}
