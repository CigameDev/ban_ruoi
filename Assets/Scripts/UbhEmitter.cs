using System.Collections;
using UnityEngine;

public class UbhEmitter : UbhMonoBehaviour
{
	[SerializeField]
	private GameObject[] _Waves;

	private int _CurrentWave;

	private UbhManager _Manager;

	private IEnumerator Start()
	{
		if (_Waves.Length == 0)
		{
			yield break;
		}
		_Manager = Object.FindObjectOfType<UbhManager>();
		while (true)
		{
			if (!_Manager.IsPlaying())
			{
				yield return 0;
				continue;
			}
			GameObject wave = Object.Instantiate(_Waves[_CurrentWave], base.transform.position, Quaternion.identity);
			wave.transform.parent = base.transform;
			while (0 < wave.transform.childCount)
			{
				yield return 0;
			}
			UnityEngine.Object.Destroy(wave);
			_CurrentWave = (int)Mathf.Repeat((float)_CurrentWave + 1f, _Waves.Length);
		}
	}
}
