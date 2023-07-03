using UnityEngine;

public class UbhTimer : UbhSingletonMonoBehavior<UbhTimer>
{
	private float _LastTime;

	private float _DeltaTime;

	private float _FrameCount;

	private bool _Pausing;

	public float DeltaTime => (!_Pausing) ? _DeltaTime : 0f;

	public float FrameCount => _FrameCount;

	protected override void Awake()
	{
		_LastTime = Time.time;
		base.Awake();
	}

	private void Update()
	{
		float time = Time.time;
		_DeltaTime = time - _LastTime;
		_LastTime = time;
		if (!_Pausing)
		{
			_FrameCount += 1f;
		}
	}

	public void Pause()
	{
		_Pausing = true;
	}

	public void Resume()
	{
		_Pausing = false;
		_LastTime = Time.time;
	}
}
