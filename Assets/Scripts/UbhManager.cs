using UnityEngine;

public class UbhManager : UbhMonoBehaviour
{
	public const int BASE_SCREEN_WIDTH = 600;

	public const int BASE_SCREEN_HEIGHT = 450;

	public bool _ScaleToFit;

	[SerializeField]
	private GameObject _PlayerPrefab;

	[SerializeField]
	private GameObject _GoTitle;

	[SerializeField]
	private GameObject _GoLetterBox;

	[SerializeField]
	private UbhScore _Score;

	private void Start()
	{
		_GoLetterBox.SetActive(!_ScaleToFit);
	}

	private void Update()
	{
		if (UbhUtil.IsMobilePlatform())
		{
			if (!IsPlaying() && Input.GetMouseButtonDown(0))
			{
				GameStart();
			}
		}
		else if (!IsPlaying() && UnityEngine.Input.GetKeyDown(KeyCode.X))
		{
			GameStart();
		}
	}

	private void GameStart()
	{
		if (_Score != null)
		{
			_Score.Initialize();
		}
		if (_GoTitle != null)
		{
			_GoTitle.SetActive(value: false);
		}
		CreatePlayer();
	}

	public void GameOver()
	{
		if (_Score != null)
		{
			_Score.Save();
		}
		if (_GoTitle != null)
		{
			_GoTitle.SetActive(value: true);
		}
		else
		{
			CreatePlayer();
		}
	}

	private void CreatePlayer()
	{
		Object.Instantiate(_PlayerPrefab, _PlayerPrefab.transform.position, _PlayerPrefab.transform.rotation);
	}

	public bool IsPlaying()
	{
		if (_GoTitle != null)
		{
			return !_GoTitle.activeSelf;
		}
		return true;
	}
}
