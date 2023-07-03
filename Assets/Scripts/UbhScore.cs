using UnityEngine;
using UnityEngine.UI;

public class UbhScore : UbhMonoBehaviour
{
	private const string HIGH_SCORE_KEY = "highScoreKey";

	private const string HIGH_SCORE_TITLE = "HighScore : ";

	[SerializeField]
	private bool _DeleteScore;

	[SerializeField]
	private Text _ScoreGUIText;

	[SerializeField]
	private Text _HighScoreGUIText;

	private int _Score;

	private int _HighScore;

	private void Start()
	{
		Initialize();
	}

	private void Update()
	{
		if (_HighScore < _Score)
		{
			_HighScore = _Score;
		}
		_ScoreGUIText.text = _Score.ToString();
		_HighScoreGUIText.text = "HighScore : " + _HighScore.ToString();
	}

	public void Initialize()
	{
		if (_DeleteScore)
		{
			PlayerPrefs.DeleteAll();
		}
		_Score = 0;
		_HighScore = PlayerPrefs.GetInt("highScoreKey", 0);
	}

	public void AddPoint(int point)
	{
		_Score += point;
	}

	public void Save()
	{
		PlayerPrefs.SetInt("highScoreKey", _HighScore);
		PlayerPrefs.Save();
		Initialize();
	}
}
