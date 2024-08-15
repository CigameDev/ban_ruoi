using com.ootii.Messages;
using DamageNumbersPro;
using DG.Tweening;
using SpaceShip.Core;
using SpaceShip.Data;
using System.Collections;
using MoreMountains.Tools;
using UnityEngine;
using AudioManager;
using SpaceShip.Audio;
using EazyEngine.UI;
using ScriptableObjectArchitecture;
using SpaceShip.SO_Data;

public class UIManager : MonoBehaviour
{
	[SerializeField] PauseSettingPanel pauseSettingPanel;
	[SerializeField] WinPanel winPanel;
	[SerializeField] LosePanel losePanel;
	[SerializeField] MotherShipPanel motherShipPanel;
	[SerializeField] RevivePanel revivePanel;
	[SerializeField] UIElement confirmPopUp;
	[SerializeField] TalentsSO talentsSO;
	public WaveCount waveCount;

	public PlaneController player;

	public GenEnemy genEnemy_Left;

	public GameObject playPanel;

	private bool check = true;
	private PlayPanel _playPanel;
	public PlayPanel PlayPanel => _playPanel;
	public GameObject hpEnemy;

	[SerializeField] GameObject clearImage;

	[SerializeField] GameObject warningPanel;

	[SerializeField] private LuckyWheelPanel luckyWheelPanel;
    [SerializeField] private DamageNumber dropMissile,dropPowerUp,dropRecover;
	[SerializeField] private DamageNumber levelUpText;
	public bool hideHUD;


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
		_playPanel = playPanel.GetComponent<PlayPanel>();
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
        UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseAll();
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

    public PlaneDataVariable planeDataVariable;
    private void StartFight()
	{

        Application.targetFrameRate = 999;
		//MapManager.Instance.SetDefaultMap();

        Time.timeScale = 1f;
		genEnemy_Left.level = 0;
		player.coin = 0;
		
		var planeData = planeDataVariable.Value;
		
		planeData.currentHealth = 0f;
		if(GameServiceManager.Instance.isResumeGame && Manager.Instance.saveData != null)
		{
			planeData.currentHealth = Manager.Instance.saveData.hp;
		}

		planeData.SetStartGame();
		planeDataVariable.ApplyEquipmentEquip(planeData);

		if (!GameServiceManager.Instance.isResumeGame)
		{
			
			if (planeData.startShooter == null)
			{
				planeData.startShooter = planeDataVariable.startShooter;
			}
			if (planeData.startShooter)
			{
				var abiItem = Manager.Instance.listAbilities.Find(x => x.id == planeData.startShooter.idAbility);
				if (abiItem != null)
				{
					Manager.Instance.UpdateSelectedAbilities(abiItem);
				}
			}

			foreach (var a in planeData.AbilityShooterItems)
			{
				var abiItem = Manager.Instance.listAbilities.Find(x => x.id == a.idAbility);
				if (abiItem != null)
				{
					Manager.Instance.UpdateSelectedAbilities(abiItem);
				}
			}
		
			foreach (var a in planeDataVariable.AbilityShooterItems)
			{
				var abiItem = Manager.Instance.listAbilities.Find(x => x.id == a.idAbility);
				if (abiItem != null)
				{
					Manager.Instance.UpdateSelectedAbilities(abiItem);
				}
			}

			Manager.Instance.SaveFirstTime();
		}

        if (planeData.startShooter == null)
        {
            planeData.startShooter = planeDataVariable.startShooter;
        }
		Manager.Instance.UpdateShooterAbilitiesStart(planeData.startShooter);

        ApplyTalentTreeStartGame();
		planeDataVariable.Value = planeData;
		// player.OnStart();
		genEnemy_Left.gameObject.SetActive(value: true);
		playPanel.SetActive(value: true);
		Manager.Instance.isEndGame = false;
		if (GameServiceManager.Instance.isResumeGame) Invoke(nameof(ApplyResumeData), 1f);
		GameDatabase.Instance.gameStateVariable.OnChangeState(GameState.StartPlay);
		MMEventManager.TriggerEvent(new PlaneStartFight()
		{
			isResume = GameServiceManager.Instance.isResumeGame,
			planeData = planeData
		});
	}

	public bool IsWeaponIDAbilityUsed(int idWeapon)
	{
		AbilityShooterItem startShooter = planeDataVariable.Value.startShooter;
		if(startShooter != null)
		{
			return idWeapon == startShooter.idAbility;
		}

		return false;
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
	private void ApplyTalentTreeStartGame()
	{
		for(int i =0;i < talentsSO.allTalents.Count;i++)
		{
            if(DataManager.Instance.talentTree.listIDTalentLearned.Contains(i))
			{
				if (!talentsSO.allTalents[i].isSpecial)
				{
					StatModifier statModifier = talentsSO.allTalents[i].talentItem.statModifier.Clone();

					if (talentsSO.allTalents[i].isPercent)
					{
                        statModifier.Value = talentsSO.allTalents[i].amount * 1f / 100f;
                    }	
					else
					{
                        statModifier.Value = talentsSO.allTalents[i].amount;
                    }	
					planeDataVariable.Value.statModifiers.Add(statModifier);
				}	
				else
				{

				}		
			}	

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
			pauseSettingPanel.show();
		//});
	}
	public void ShowPauseSettingPanel()
	{
        player.GetComponent<ShakeCamera>().Shake(0.1f, -1f);
        pauseSettingPanel.show();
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
			losePanel.show();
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



	public void RestartBtnGameOverPanel()
	{
		OnRestartGame();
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
			UbhObjectPool.ReleaseGameObjectProxy(go);
		}
		GameObject[] array5 = GameObject.FindGameObjectsWithTag("PlayerBullet");
		GameObject[] array6 = array5;
		foreach (GameObject go2 in array6)
		{
			UbhObjectPool.ReleaseGameObjectProxy(go2);
		}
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
		if (hideHUD) return;
		clearImage.SetActive(true);
	}	

	public void ShowWarningPanel(bool isShow)
	{
		if (hideHUD) return;
		warningPanel.SetActive(isShow);
	}	

	public void ShowGameOverPanel()
	{
		losePanel.show();
	}

	public void ShowWaveCount(int waveCurrent,int totalWave)
	{
		if (hideHUD) return;
		waveCount.show();
		waveCount.SetWaveText(waveCurrent,totalWave);
	}	

	public void ShowWinPanel()
	{
		winPanel.show();
	}	

	public void ShowRevivePanel()
	{
		revivePanel.show();
	}	
	public void ShowConfirmPopup()
	{
		confirmPopUp.show();
	}	
	public void HideConfirmPopup()
	{
		confirmPopUp.close();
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
        SoundManager.FastPlaySound(AudioConstant.ROCKETCOLLECT_SFX);

    }
    public void SpawnDropPowerUp()
	{
        string des = I2.Loc.LocalizationManager.GetTranslation("DropItem/PowerUp");

        dropPowerUp.Spawn(player.transform.position + Vector3.up * 1.5f, des);
		SoundManager.FastPlaySound(AudioConstant.POWERUP_SFX);

    }	
	public void SpawnDropRecover()
	{
        string des = I2.Loc.LocalizationManager.GetTranslation("DropItem/MiniHP");

        dropRecover.Spawn(player.transform.position + Vector3.up * 1.5f, des);
        SoundManager.FastPlaySound(AudioConstant.LEVELUP_SFX);

    }

	public void SpawnDropEquipment(string equipmentName, string rarity)
	{
		string des = rarity + " " + equipmentName;

		dropRecover.Spawn(player.transform.position + Vector3.up * 1.5f, des);
	}
	public void SpawnLevelUptext(string text)
	{
        if (levelUpText != null)
        {
            levelUpText.Spawn(player.transform.position + Vector3.up * 1.5f, text);

        }
		SoundManager.FastPlaySound(AudioConstant.LEVELUP_SFX);

    }
	public void ShowPauseButton(bool isShow)
	{
		if(_playPanel == null)
		{
			_playPanel = GetComponent<PlayPanel>();
		}
		_playPanel.ShowPauseButton(isShow);
	}
}

[System.Serializable]
public class LoadResumeDoneEvent
{
	
}

[System.Serializable]
public class PlaneStartFight
{
	public bool isResume;
	public PlaneData planeData;
}
