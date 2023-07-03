using UnityEngine;

public class UbhSetting : UbhMonoBehaviour
{
	[Range(0f, 2f)]
	public int _VsyncCount = 1;

	[Range(0f, 60f)]
	public int _FrameRate = 60;

	private void Start()
	{
		SetValue();
	}

	private void OnValidate()
	{
		SetValue();
	}

	private void Update()
	{
		if (UbhUtil.IsMobilePlatform() && UnityEngine.Input.GetKey(KeyCode.Escape))
		{
			Application.Quit();
		}
	}

	private void SetValue()
	{
		_VsyncCount = Mathf.Clamp(_VsyncCount, 0, 2);
		QualitySettings.vSyncCount = _VsyncCount;
		_FrameRate = Mathf.Clamp(_FrameRate, 1, 120);
		Application.targetFrameRate = _FrameRate;
	}
}
