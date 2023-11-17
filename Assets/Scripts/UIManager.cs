using DG.Tweening;
using Game02ToolEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
	public Text scoreClassic;

	public Text scoreFreeStyle;

	public GameObject touchMoveOptionPanel;

	public GameObject directMoveOptionPanel;

	public GameObject mainPanel;

	public GameObject optionPanel;

	public GameObject highScorePanel;

	public Slider audioSlider;

	public PlaneController player;

	public GenEnemy genEnemy_Left;

	public GenEnemy genEnemy_Right;

	public Image healthBar;

	public Image coundDownItem;

	public Image countDownAim;

	public Image countDownDantoa;

	public Image countDownLaser;

	public Image countDownShield;

	public Image countDownMagnet;

	public Text scoreText;

	public Text levelText;

	public Text scoreTextGameOverPanel;

	public Text levelTextGameOverPanel;

	public Text levelTextPlayPanel;

	public Text LevelObj;

	public Text scoreTextWinPanel;

	public Image sound;

	public Image sound1;

	public GameObject playPanel;

	public GameObject winPanel;

	public GameObject gameOverPanel;

	public GameObject pausePanel;

	public GameObject completeLevel;

	public GameObject healthObj;

	public GameObject countDownItemObj;

	public GameObject touchMove;

	public GameObject directMove;

	public GameObject bgLevel;

	public Sprite activeSound;

	public Sprite deactiveSound;

	public Scroll scrollBg;

	private bool check = true;

	public Transform trnPlayer;

	public Transform trnTitle;

	public Transform trnBtnClassic;

	public Transform trnBtnFreeStyle;

	public Transform trnBtnOther;

	private Vector3 posPlayer;

	public GameObject goEffPlayer;

	public Button btnShowVideo;

    //public Admobs admob;

    public static UIManager Instance
	{
		get;
		private set;
	}

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		if (PlayerPrefs.GetInt("IsSetAudio") == 0)
		{
			PlayerPrefs.SetFloat("Audio", 1f);
			PlayerPrefs.SetInt("IsSetAudio", 1);
		}
		scoreClassic.text = string.Empty + PlayerPrefs.GetInt("ScoreClassic");
		scoreFreeStyle.text = string.Empty + PlayerPrefs.GetInt("ScoreFreeStyle");
		if (PlayerPrefs.GetInt("Move") == 0)
		{
			directMoveOptionPanel.SetActive(value: true);
			touchMoveOptionPanel.SetActive(value: false);
			directMove.SetActive(value: true);
			touchMove.SetActive(value: false);
		}
		else
		{
			directMoveOptionPanel.SetActive(value: false);
			touchMoveOptionPanel.SetActive(value: true);
			directMove.SetActive(value: false);
			touchMove.SetActive(value: true);
		}
		if (PlayerPrefs.GetFloat("Audio") > 0f)
		{
			sound.sprite = activeSound;
			sound1.sprite = activeSound;
		}
		else
		{
			sound.sprite = deactiveSound;
			sound1.sprite = deactiveSound;
		}
		audioSlider.value = PlayerPrefs.GetFloat("Audio");
        //admob = GameObject.Find("Admob").GetComponent<Admobs>();
        //admob.RequestInterstitial();
    }

	public void SetScrollBG(float speed = 0.2f)
	{
		scrollBg.speed = speed;
	}

	private void DefaultMain()
	{
		MonoBehaviour.print("=> 01");
		mainPanel.SetActive(value: false);
		goEffPlayer.SetActive(value: false);
		trnTitle.localPosition += new Vector3(0f, -500f);
		trnBtnOther.localPosition += new Vector3(0f, 800f);
		trnBtnClassic.localPosition += new Vector3(800f, 0f);
		trnBtnFreeStyle.localPosition += new Vector3(-800f, 0f);
		trnPlayer.localPosition += new Vector3(0f, -1500f);
	}

	private void EffectChangeScene()
	{
		goEffPlayer.SetActive(value: true);
		Transform target = trnTitle;
		Vector3 localPosition = trnTitle.localPosition;
		target.DOLocalMoveY(localPosition.y + 500f, 0.3f);
		Transform target2 = trnBtnOther;
		Vector3 localPosition2 = trnBtnOther.localPosition;
		target2.DOLocalMoveY(localPosition2.y - 800f, 0.3f);
		Transform target3 = trnBtnClassic;
		Vector3 localPosition3 = trnBtnClassic.localPosition;
		target3.DOLocalMoveX(localPosition3.x - 800f, 0.3f);
		Transform target4 = trnBtnFreeStyle;
		Vector3 localPosition4 = trnBtnFreeStyle.localPosition;
		target4.DOLocalMoveX(localPosition4.x + 800f, 0.3f);
		Transform target5 = trnPlayer;
		Vector3 localPosition5 = trnPlayer.localPosition;
		target5.DOLocalMoveY(localPosition5.y + 1500f, 3f).SetEase(Ease.InOutExpo).OnComplete(delegate
		{
			Start1();
			SetScrollBG();
			DefaultMain();
		});
	}

	private void Start1()
	{
		Application.targetFrameRate = 999;
		//MapManager.Instance.SetDefaultMap();
		
		Time.timeScale = 1f;
		genEnemy_Left.level = 0;
		genEnemy_Right.level = 0;
		player.coin = 0;
		genEnemy_Right.gameObject.SetActive(value: true);
		genEnemy_Left.gameObject.SetActive(value: true);
		player.OnStart();
		if (PlayerPrefs.GetInt("Mode") == 0)
		{
			bgLevel.SetActive(value: false);
		}
		else
		{
			bgLevel.SetActive(value: false);
		}
		playPanel.SetActive(value: true);
		gameOverPanel.SetActive(value: false);
		winPanel.SetActive(value: false);
		pausePanel.SetActive(value: false);
		Manager.Instance.isEndGame = false;
		MonoBehaviour.print("=> 02");
		mainPanel.SetActive(value: false);
		highScorePanel.SetActive(value: false);
		optionPanel.SetActive(value: false);
		if (GameServiceManager.Instance.isResumeGame) Invoke(nameof(ApplyResumeData), 1f);
	}

	public void OnStartGame()
	{
		Manager.isShowVideo = false;
		if (check)
		{
			SetScrollBG(1f);
			EffectChangeScene();
		}
		else
		{
			SetScrollBG();
			Start1();
			check = true;
		}
	}

	public void ApplyResumeData()
    {
		Manager.Instance.ApplyAbilities();
	}

	public void OnContinueGame()
	{
		Time.timeScale = 1f;
		player.OnStart();
		playPanel.SetActive(value: true);
		gameOverPanel.SetActive(value: false);
		winPanel.SetActive(value: false);
		pausePanel.SetActive(value: false);
		MonoBehaviour.print("=> 03");
		mainPanel.SetActive(value: false);
		highScorePanel.SetActive(value: false);
		optionPanel.SetActive(value: false);
		Manager.Instance.isEndGame = false;
		genEnemy_Right.gameObject.SetActive(value: true);
		genEnemy_Left.gameObject.SetActive(value: true);
	}

	public void OnPauseGame()
	{
        //Advertisements.Instance.ShowInterstitial((UnityAction)delegate
        //{
        //admob.ShowAds();

            Time.timeScale = 0f;
			player.GetComponent<ShakeCamera>().Shake(0.1f, -1f);
			playPanel.SetActive(value: false);
			gameOverPanel.SetActive(value: false);
			winPanel.SetActive(value: false);
			pausePanel.SetActive(value: true);
			MonoBehaviour.print("=> 04");
			mainPanel.SetActive(value: false);
			highScorePanel.SetActive(value: false);
			optionPanel.SetActive(value: false);
		//});
	}

	public void OnResumeGame()
	{
		Time.timeScale = 1f;
		playPanel.SetActive(value: true);
		gameOverPanel.SetActive(value: false);
		winPanel.SetActive(value: false);
		pausePanel.SetActive(value: false);
		MonoBehaviour.print("=> 05");
		mainPanel.SetActive(value: false);
		highScorePanel.SetActive(value: false);
		optionPanel.SetActive(value: false);
	}

	public void OnRestartGame()
	{
		Time.timeScale = 1f;
		check = false;
		genEnemy_Left.level = 0;
		genEnemy_Right.level = 0;
		OnStartGame();
		player.coin = 0;
		player.OnStart();
		DestroyGameObject();
		genEnemy_Right.gameObject.SetActive(value: true);
		genEnemy_Left.gameObject.SetActive(value: true);
		levelText.gameObject.SetActive(value: false);
	}

	public void OnClickShowVideo()
	{
        //Advertisements.Instance.ShowRewardedVideo(PlaneController.Instance.HoiSinh);
        //admob.RewardShow();

    }

	public void OnGameOver()
	{
		//PlaneController.Instance.HoiSinh(true);
		//return;
        //admob.ShowAds();
        //Advertisements.Instance.ShowInterstitial((UnityAction)delegate
        //{
        Time.timeScale = 0f;
			btnShowVideo.interactable = !Manager.isShowVideo;
			playPanel.SetActive(value: false);
			gameOverPanel.SetActive(value: true);
			winPanel.SetActive(value: false);
			pausePanel.SetActive(value: false);
			SetScoreGameOverPanel();
			levelTextGameOverPanel.text = levelTextPlayPanel.text;
		//});
	}

	public void GameOver2()
	{
        //Advertisements.Instance.ShowInterstitial((UnityAction)delegate
        //{
        //admob.ShowAds();
        DestroyGameObject();
			genEnemy_Right.gameObject.SetActive(value: false);
			genEnemy_Left.gameObject.SetActive(value: false);
			if (PlayerPrefs.GetInt("Mode") == 0)
			{
				LevelObj.gameObject.SetActive(value: true);
				SetLevelGameOverPanel();
			}
			else
			{
				LevelObj.gameObject.SetActive(value: false);
			}
			MonoBehaviour.print("=> 06");
			mainPanel.SetActive(value: false);
			highScorePanel.SetActive(value: false);
			optionPanel.SetActive(value: false);
			PressedButtonBack();
		//});
	}

	public void OnWinGame()
	{
		playPanel.SetActive(value: false);
		gameOverPanel.SetActive(value: false);
		winPanel.SetActive(value: true);
		pausePanel.SetActive(value: false);
		player.gameObject.SetActive(value: false);
		DestroyGameObject();
		genEnemy_Right.gameObject.SetActive(value: false);
		genEnemy_Left.gameObject.SetActive(value: false);
		player.gameObject.SetActive(value: false);
		SetScoreWinPanel();
		MonoBehaviour.print("=> 07");
		mainPanel.SetActive(value: false);
		highScorePanel.SetActive(value: false);
		optionPanel.SetActive(value: false);
	}

	public void OnCompleteLevel()
	{
		completeLevel.GetComponent<Animator>().SetBool("levelAnim", value: true);
		SetLevelText();
		levelText.gameObject.SetActive(value: true);
	}

	public void SetScoreGameOverPanel()
	{
		scoreTextGameOverPanel.text = string.Empty + player.coin;
		switch (PlayerPrefs.GetInt("Mode"))
		{
		case 0:
			if (player.coin > PlayerPrefs.GetInt("ScoreClassic"))
			{
				PlayerPrefs.SetInt("ScoreClassic", player.coin);
			}
			break;
		case 1:
			if (player.coin > PlayerPrefs.GetInt("ScoreFreeStyle"))
			{
				PlayerPrefs.SetInt("ScoreFreeStyle", player.coin);
			}
			break;
		}
	}

	public void PressedButtonSound()
	{
		if (PlayerPrefs.GetFloat("Audio") > 0f)
		{
			sound.sprite = deactiveSound;
			sound1.sprite = deactiveSound;
			PlayerPrefs.SetFloat("Audio", 0f);
			AudioListener.volume = 0f;
		}
		else
		{
			sound.sprite = activeSound;
			sound1.sprite = activeSound;
			PlayerPrefs.SetFloat("Audio", 1f);
			AudioListener.volume = 1f;
		}
		audioSlider.value = PlayerPrefs.GetFloat("Audio");
	}

	public void PressedTouchButton()
	{
		PlayerPrefs.SetInt("Move", 1);
		directMove.SetActive(value: false);
		touchMove.SetActive(value: true);
		directMoveOptionPanel.SetActive(value: false);
		touchMoveOptionPanel.SetActive(value: true);
	}

	public void PressedDirectButton()
	{
		PlayerPrefs.SetInt("Move", 0);
		directMove.SetActive(value: true);
		touchMove.SetActive(value: false);
		directMoveOptionPanel.SetActive(value: true);
		touchMoveOptionPanel.SetActive(value: false);
	}

	public void RestartBtnPausePanel()
	{
		genEnemy_Right.gameObject.SetActive(value: false);
		genEnemy_Left.gameObject.SetActive(value: false);
		genEnemy_Left.level = 0;
		genEnemy_Right.level = 0;
		DestroyGameObject();
		completeLevel.GetComponent<Animator>().SetBool("levelAnim", value: false);
		Time.timeScale = 1f;
		OnRestartGame();
	}

	public void RestartBtnGameOverPanel()
	{
		OnRestartGame();
	}

	public void SetScoreWinPanel()
	{
		scoreTextWinPanel.text = string.Empty + player.coin;
		switch (PlayerPrefs.GetInt("Mode"))
		{
		case 0:
			if (player.coin > PlayerPrefs.GetInt("ScoreClassic"))
			{
				PlayerPrefs.SetInt("ScoreClassic", player.coin);
			}
			break;
		case 1:
			if (player.coin > PlayerPrefs.GetInt("ScoreFressStyle"))
			{
				PlayerPrefs.GetInt("ScoreFressStyle", player.coin);
			}
			break;
		}
	}

	public void SetHealthBarPlayPanel()
	{
		if (PlayerPrefs.GetInt("Mode") == 0)
		{
			healthObj.SetActive(value: true);
			healthBar.fillAmount = player.preHP / player.HPmax;
		}
		else
		{
			healthObj.SetActive(value: false);
		}
	}

	public void SetScorePlayPanel()
	{
		scoreText.text = string.Empty + player.coin;
	}

	public void SetLevelText()
	{
		levelText.text = "Level " + (genEnemy_Left.level + 1);
		if (genEnemy_Left.level + 1 < 10)
		{
			levelTextPlayPanel.text = "0" + (genEnemy_Left.level + 1);
		}
		else
		{
			levelTextPlayPanel.text = string.Empty + (genEnemy_Left.level + 1);
		}
	}

	public void SetLevelGameOverPanel()
	{
		levelTextGameOverPanel.text = string.Empty + (genEnemy_Left.level + 1);
	}

	public void ActiveCountDownItem(float time)
	{
		countDownItemObj.SetActive(value: true);
		coundDownItem.fillAmount = time;
	}

	public void ActiveCountDownAim(float time)
	{
		countDownAim.gameObject.SetActive(value: true);
		countDownAim.fillAmount = time;
	}

	public void ActiveCountDownDantoa(float time)
	{
		countDownDantoa.gameObject.SetActive(value: true);
		countDownDantoa.fillAmount = time;
	}

	public void ActiveCountDownLaser(float time)
	{
		countDownLaser.gameObject.SetActive(value: true);
		countDownLaser.fillAmount = time;
	}

	public void ActiveCountDownShield(float time)
	{
		countDownShield.gameObject.SetActive(value: true);
		countDownShield.fillAmount = time;
	}

	public void ActiveCountDownMagnet(float time)
	{
		countDownMagnet.gameObject.SetActive(value: true);
		countDownMagnet.fillAmount = time;
	}

	public void DeactiveCountDownItem()
	{
		countDownItemObj.SetActive(value: false);
		coundDownItem.fillAmount = 1f;
	}

	public void DeactiveCountDownAim()
	{
		countDownAim.gameObject.SetActive(value: false);
		countDownAim.fillAmount = 1f;
	}

	public void DeactiveCountDownDantoa()
	{
		countDownDantoa.gameObject.SetActive(value: false);
		countDownDantoa.fillAmount = 1f;
	}

	public void DeactiveCountDownLaser()
	{
		countDownLaser.gameObject.SetActive(value: false);
		countDownLaser.fillAmount = 1f;
	}

	public void DeactiveCountDownShield()
	{
		countDownShield.gameObject.SetActive(value: false);
		countDownShield.fillAmount = 1f;
	}

	public void DeactiveCountDownMagnet()
	{
		countDownMagnet.gameObject.SetActive(value: false);
		countDownMagnet.fillAmount = 1f;
	}

	public void PressedButtonClassic()
	{
		PlayerPrefs.SetInt("Mode", 0);
		OnStartGame();
	}

	public void PressedButtonFreestyle()
	{
		PlayerPrefs.SetInt("Mode", 1);
		OnStartGame();
	}

	public void PressedButtonHighScore()
	{
		MonoBehaviour.print("=> 08");
		mainPanel.SetActive(value: false);
		highScorePanel.SetActive(value: true);
		optionPanel.SetActive(value: false);
		playPanel.SetActive(value: false);
		gameOverPanel.SetActive(value: false);
		winPanel.SetActive(value: false);
		pausePanel.SetActive(value: false);
		scoreClassic.text = string.Empty + PlayerPrefs.GetInt("ScoreClassic");
		scoreFreeStyle.text = string.Empty + PlayerPrefs.GetInt("ScoreFreeStyle");
	}

	public void PressedButtonSetting()
	{
		MonoBehaviour.print("=> 10");
		mainPanel.SetActive(value: false);
		highScorePanel.SetActive(value: false);
		optionPanel.SetActive(value: true);
		playPanel.SetActive(value: false);
		gameOverPanel.SetActive(value: false);
		winPanel.SetActive(value: false);
		pausePanel.SetActive(value: false);
	}

	public void PressedButtonHomePausePanel()
	{
		player.gameObject.SetActive(value: false);
		DestroyGameObject();
		genEnemy_Right.gameObject.SetActive(value: false);
		genEnemy_Left.gameObject.SetActive(value: false);
		//levelText.gameObject.SetActive(value: false);
		completeLevel.GetComponent<Animator>().SetBool("levelAnim", value: false);
		MonoBehaviour.print("=> 11");
		mainPanel.SetActive(value: true);
		highScorePanel.SetActive(value: false);
		optionPanel.SetActive(value: false);
		playPanel.SetActive(value: false);
		gameOverPanel.SetActive(value: false);
		winPanel.SetActive(value: false);
		pausePanel.SetActive(value: false);
		Time.timeScale = 1f;
		MonoBehaviour.print("HOME!!!" + mainPanel.activeInHierarchy);
		SceneManager.LoadScene("TitleScene");
	}

	public void PressedButtonBack()
	{
		PressedButtonHomePausePanel();
	}

	public void PressedTouchButtonOptionPanel()
	{
		PlayerPrefs.SetInt("Move", 1);
		Time.timeScale = 1f;
		directMoveOptionPanel.SetActive(value: false);
		touchMoveOptionPanel.SetActive(value: true);
		directMove.SetActive(value: false);
		touchMove.SetActive(value: true);
	}

	public void PressedDirectButtonOptionPanel()
	{
		PlayerPrefs.SetInt("Move", 0);
		Time.timeScale = 1f;
		directMoveOptionPanel.SetActive(value: true);
		touchMoveOptionPanel.SetActive(value: false);
		directMove.SetActive(value: true);
		touchMove.SetActive(value: false);
	}

	public void ChangeAudioSlider()
	{
		PlayerPrefs.SetFloat("Audio", audioSlider.value);
		AudioListener.volume = PlayerPrefs.GetFloat("Audio");
		if (PlayerPrefs.GetFloat("Audio") > 0f)
		{
			sound.sprite = activeSound;
		}
		else
		{
			sound.sprite = deactiveSound;
		}
	}

	public void PressButtonRate()
	{
		Application.OpenURL("");
	}

	public void DestroyGameObject()
	{
		genEnemy_Right.DestroyAllEnemies();
		genEnemy_Left.DestroyAllEnemies();
		GameObject[] array = GameObject.FindGameObjectsWithTag("Item");
		GameObject[] array2 = array;
		foreach (GameObject obj in array2)
		{
			obj.Recycle();
		}
		GameObject[] array3 = GameObject.FindGameObjectsWithTag("EnemyBullet");
		GameObject[] array4 = array3;
		foreach (GameObject go in array4)
		{
			UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(go);
		}
		GameObject[] array5 = GameObject.FindGameObjectsWithTag("PlayerBullet");
		GameObject[] array6 = array5;
		foreach (GameObject go2 in array6)
		{
			UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseGameObject(go2);
		}
	}

	public void SetPlayerControll(bool enable)
    {
		player.SetEnableControll(enable);
    }
}
