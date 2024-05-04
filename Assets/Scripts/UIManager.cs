using com.ootii.Messages;
using DamageNumbersPro;
using DG.Tweening;
using Game02ToolEditor;
using SpaceShip.Core;
using SpaceShip.Data;
using System.Collections;
using System.Runtime.CompilerServices;
using MoreMountains.Tools;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{

	[SerializeField] PauseSettingPanel pauseSettingPanel;
	[SerializeField] WinPanel winPanel;
	[SerializeField] LosePanel losePanel;
	[SerializeField] MotherShipPanel motherShipPanel;
	[SerializeField] RevivePanel revivePanel;

	public WaveCount waveCount;

	public PlaneController player;

	public GenEnemy genEnemy_Left;

	public Image coundDownItem;

	public Image countDownAim;

	public Image countDownDantoa;

	public Image countDownLaser;

	public Image countDownShield;

	public Image countDownMagnet;

	public GameObject playPanel;

	public GameObject completeLevel;

	public GameObject healthObj;

	public GameObject countDownItemObj;

	public GameObject bgLevel;

	private bool check = true;

	public Button btnShowVideo;

	public GameObject hpEnemy;

	[SerializeField] GameObject clearImage;

	[SerializeField] GameObject warningPanel;

	[SerializeField] GameObject cheatPanel;

	[SerializeField] private LuckyWheelPanel luckyWheelPanel;
    [SerializeField] private DamageNumber dropMissile,dropPowerUp,dropRecover;
	[SerializeField] private DamageNumber levelUpText;


    private bool isLuckyWheelOpening;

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

		//admob = GameObject.Find("Admob").GetComponent<Admobs>();
		//admob.RequestInterstitial();

		//OnStartGame();
	}

	public void EffectWinMap()
	{
        MessageDispatcher.SendMessage(this, EventsMessages.CHANGE_SPEED_BG, GameConst.MAX_SPEED_BG, 0f);
        Transform tfPlayer = player.transform;
		float yTarget = tfPlayer.position.y -2f;
        player.SetControllPlayer(false);
        Transform visualTfPlayer = player.GetVisualTransform();

        Sequence sequence = DOTween.Sequence();
        sequence.AppendInterval(1f);
		//sequence.Append(tfPlayer.DOMoveY(yTarget, 1f).SetEase(Ease.OutQuart));
		//sequence.Append(tfPlayer.DOMove(player.pointBornPlayer.position, 1f).SetEase(Ease.OutQuart));
		sequence.Append(tfPlayer.DOMove(new Vector2(0,yTarget), 1f).SetEase(Ease.OutQuart));
        sequence.AppendInterval(0.2f);
        sequence.Append(tfPlayer.DOMoveY(9f, 0.5f).SetEase(Ease.InOutQuad));
        sequence.Join(visualTfPlayer.DOScale(1.2f, 0.5f));
        //sequence.Join(tfPlayer.DOScale(1.2f, 0.5f));
        sequence.AppendInterval(0.5f);


        sequence.AppendCallback(() =>
        {
            ShowWinPanel();
            MessageDispatcher.SendMessage(this, EventsMessages.CHANGE_SPEED_BG, 1f, 0.2f);
        });
        sequence.Play();

    }
    private void EffectChangeScene()
	{
		var timeFlyUp = 1f;
		var timeFlyDown = 1.5f;
		Transform tfPlayer = player.transform;
		player.SetControllPlayer(false);
		Transform visualTfPlayer = player.GetVisualTransform();

        Sequence sequence = DOTween.Sequence();
        sequence.AppendInterval(0.75f);
		
        sequence.Append(tfPlayer.DOMoveY(1f, timeFlyUp).SetEase(Ease.InOutExpo));
        sequence.Join(visualTfPlayer.DOScale(2f, timeFlyUp));
		
        sequence.Append(tfPlayer.DOMoveY(player.pointBornPlayer.position.y, timeFlyDown).SetEase(Ease.InOutExpo));
        sequence.Join(visualTfPlayer.DOScale(1f, timeFlyDown));

        sequence.AppendInterval(0.5f);

        sequence.AppendCallback(() =>
        {
            MessageDispatcher.SendMessage(this, EventsMessages.CHANGE_SPEED_BG, 1f, 0f);

			//StartFight();
			if (DataManager.Instance.IsHasLastSaved())
			{
				StartFight();
			}
			else  
			{
				StartFight();
            }
        });

        sequence.Play();
    }
    private void StartFight()
	{

        Application.targetFrameRate = 999;
		//MapManager.Instance.SetDefaultMap();

        Time.timeScale = 1f;
		genEnemy_Left.level = 0;
		player.coin = 0;
		player.OnStart();
		genEnemy_Left.gameObject.SetActive(value: true);
        if (PlayerPrefs.GetInt("Mode") == 0)
		{
			bgLevel.SetActive(value: false);
		}
		else
		{
			bgLevel.SetActive(value: false);
		}
		playPanel.SetActive(value: true);
		Manager.Instance.isEndGame = false;
		//mainPanel.SetActive(value: false);
		//optionPanel.SetActive(value: false);
		if (GameServiceManager.Instance.isResumeGame) Invoke(nameof(ApplyResumeData), 1f);
		GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.StartPlay);
	}
 
	

    public void OnStartGame()
	{
		GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.PrePlay);
		Manager.isShowVideo = false;
		if (check)
		{
			EffectChangeScene();
		}
		else
		{
			StartFight();
			check = true;
		}
	}

	public void ApplyResumeData()
    {
		Manager.Instance.ApplyAbilities();
		MMEventManager.TriggerEvent(new LoadResumeDoneEvent());
	}

	
	//dang dung o inspector ,cho vao trong sau
	public void OnPauseGame()
	{
        //Advertisements.Instance.ShowInterstitial((UnityAction)delegate
        //{
        //admob.ShowAds();

            //Time.timeScale = 0f;
			player.GetComponent<ShakeCamera>().Shake(0.1f, -1f);
			playPanel.SetActive(value: false);
			pauseSettingPanel.ShowPopup();
		//});
	}
	public void ShowPauseSettingPanel()
	{
        player.GetComponent<ShakeCamera>().Shake(0.1f, -1f);
        pauseSettingPanel.ShowPopup();
		playPanel.SetActive(false);
    }
	public void OnResumeGame()
	{
		Time.timeScale = 1f;
        playPanel.SetActive(value: true);

    }

    public void OnRestartGame()
	{
		Time.timeScale = 1f;
		check = false;
		genEnemy_Left.level = 0;
		OnStartGame();
		player.coin = 0;
		player.OnStart();
		DestroyGameObject();
		genEnemy_Left.gameObject.SetActive(value: true);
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

        //Time.timeScale = 0f;
			//btnShowVideo.interactable = !Manager.isShowVideo;
			playPanel.SetActive(value: false);
			losePanel.ShowPopup();
			//levelTextGameOverPanel.text = levelTextPlayPanel.text;
		//});
	}

	public void OnWinGame()
	{
		playPanel.SetActive(value: false);
		DestroyGameObject();
		genEnemy_Left.gameObject.SetActive(value: false);
		player.gameObject.SetActive(value: false);
	}

	public void OnCompleteLevel()
	{
		completeLevel.GetComponent<Animator>().SetBool("levelAnim", value: true);
	}


	public void RestartBtnPausePanel()
	{
		genEnemy_Left.gameObject.SetActive(value: false);
		genEnemy_Left.level = 0;
		DestroyGameObject();
		completeLevel.GetComponent<Animator>().SetBool("levelAnim", value: false);
		Time.timeScale = 1f;
		OnRestartGame();
	}

	public void RestartBtnGameOverPanel()
	{
		OnRestartGame();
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

	public void PressedButtonHomePausePanel()
	{
		player.gameObject.SetActive(value: false);
		DestroyGameObject();
		genEnemy_Left.gameObject.SetActive(value: false);
		completeLevel.GetComponent<Animator>().SetBool("levelAnim", value: false);
		MonoBehaviour.print("=> 11");
		playPanel.SetActive(value: false);
		Time.timeScale = 1f;
		SceneManager.LoadScene("TitleScene");
	}

	public void PressedButtonBack()
	{
		PressedButtonHomePausePanel();
	}

	public void PressButtonRate()
	{
		Application.OpenURL("");
	}

	public void DestroyGameObject()
	{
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

	public void ShowCheatPanel()
	{
		if (cheatPanel == null) return;
		cheatPanel.gameObject.SetActive(true);
	}	

	public void ShakeScreen(float power,float duration)
	{
        player.GetComponent<ShakeCamera>().Shake(power, duration);
    }
    public void SetPlayerControll(bool enable)
    {
		player.SetControllPlayer(enable);//điều khiển được thì nhận damage (true,false)
		//player.TakeNoDamageEndWave(!enable);
    }

	public void ShowHPEnemy(bool isShow)
	{
		hpEnemy.SetActive(isShow);
	}	


	public void ShowClearImage()
	{
		clearImage.SetActive(true);
	}	

	public void ShowWarningPanel(bool isShow)
	{
		warningPanel.SetActive(isShow);
	}	

	public void ShowGameOverPanel()
	{
		losePanel.ShowPopup();
	}

	public void ShowWaveCount(int waveCurrent,int totalWave)
	{
		waveCount.ShowPopup();
		waveCount.SetWaveText(waveCurrent,totalWave);
	}	

	public void ShowWinPanel()
	{
		winPanel.ShowPopup();
	}	

	public void ShowRevivePanel()
	{
		revivePanel.ShowPopup();
	}	
	
	public bool IsPlaneRightScreen()
	{
		if(player == null)
		{
			Debug.LogError("Player bi null");
		}

		return player.transform.position.x >= 0;
	}	

	public void OpenLuckyWheel()
    {
		StartCoroutine(CoroutineOpenLuckyWheel());
    }

    private IEnumerator CoroutineOpenLuckyWheel()
    {
		yield return new WaitForSeconds(3.5f);
		if (Manager.Instance.isEndGame) yield break;
		luckyWheelPanel.Open();
	}

    public bool CheckLuckyWheelOpen()
    {
		return isLuckyWheelOpening;
    }

	public void SetLuckyWheelOpening(bool isOpen)
    {
		isLuckyWheelOpening = isOpen;
    }

	public void ShowMotherShipPanel()
	{
		motherShipPanel.Show();
	}	
    public void SpawnDropMissile()
    {
        string des = I2.Loc.LocalizationManager.GetTranslation("DropItem/Missile");

        dropMissile.Spawn(player.transform.position + Vector3.up * 1.5f, des);
	}	
	public void SpawnDropPowerUp()
	{
        string des = I2.Loc.LocalizationManager.GetTranslation("DropItem/PowerUp");

        dropPowerUp.Spawn(player.transform.position + Vector3.up * 1.5f, des);
    }	
	public void SpawnDropRecover()
	{
        string des = I2.Loc.LocalizationManager.GetTranslation("DropItem/MiniHP");

        dropRecover.Spawn(player.transform.position + Vector3.up * 1.5f, des);
    }	
	public void SpawnLevelUptext(string text)
	{
        if (levelUpText != null)
        {
            levelUpText.Spawn(player.transform.position + Vector3.up * 1.5f, text);

        }

    }
}

[System.Serializable]
public class LoadResumeDoneEvent
{
	
}
