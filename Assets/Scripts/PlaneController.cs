using com.ootii.Messages;
using Spine;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.SO_Data;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using SpaceShip.Data;
using SpaceShip.Utils;
using AudioManager;
using Sisus.ComponentNames;
using SpaceShip.Audio;
using Ilumisoft.VisualStateMachine;

public class PlaneController : MonoBehaviour, IDamager,IOwnerEffect,IAbilityOwner
{
    public PlaneDataVariable planeDataVariable;

    public PlaneData PlaneData => planeDataVariable.Value;
    
    public bool isAim;

    public float HPmax;

    public float preHP;

    public int coin;

    public int speedMove;

    public float distanceToHand;

    public Animator anim;

    private bool canController;

    private bool isClick;

    private Vector2 tPos1;

    private Vector2 tPos2;

    private int lv = 5;

    private Vector3 playerPosBeforeClicked;

    private GameObject genEnemy;

    public GameObject[] LvPlayers;

    public GameObject _ExplosionPrefab;

    public GameObject _ExplosionBoom;

    public GameObject bulletSpread;

    public GameObject laser;

    public GameObject boomItem;

    public Transform objectPool;

    public Transform pointBornPlayer;

    public PlaneAttackPartern planeATKPartern;

    public bool isCountDown;

    public float startTime;

    public float timeItemActive;

    public bool isAimCountDown;

    public float AimstartTime;

    public float AimtimeItemActive;

    public bool isDantoaCountDown;

    public float DantoastartTime;

    public float DantoatimeItemActive;

    public bool isLaserCountDown;

    public float LaserstartTime;

    public float LasertimeItemActive;

    public bool isShieldCountDown;

    public float ShieldstartTime;

    public float ShieldtimeItemActive;

    public bool isMagnetCountDown;

    public float MagnetstartTime;

    public float MagnettimeItemActive;

    [Header("Attack Partern Prefab")] public GameObject spreadPartern;

    public GameObject twistPartern;

    public GameObject crossingPartern;

    public AtkParternController atkParternController;

    public float outputDamage;




	[Header("Character Stats")]
	public CharacterStatComponent characterStats;
    [Header("Character Stats Raw")]
    private CharacterStatComponent _characterStatsRaw;

    public CharacterStatComponent CharacterStatsRaw
    {
        get
        {
            if (_characterStatsRaw == null)
            {
                _characterStatsRaw = GetComponents<CharacterStatComponent>()
                    .FirstOrDefault(x => x.GetType() == typeof(CharacterStatComponent));
            }

            return _characterStatsRaw;
        }
    }

    #region child damager manager

    private List<IDamager> _damagers = new();


    private void UpdateOwnerAllDamagers()
    {
        foreach (var d in _damagers)
        {
            d.SetOwner(GetOwner());
        }
    }

    #endregion

    #region Component
    public HealthManager healthManager;
    public ImmortalManager immortalManager;
	public HPPlaneManager hPPlaneManager;
    #endregion

    public StateMachine planeStateMachine;
    public float blindDuration = 5f;

    private float height;

    private float width;

    private bool turning;

    private float enemyDmg;

    private float crashDamage;
	private bool _isLoadSettingsDone;
	

	private Action actionPlaneDie;

    [SerializeField] private List<PlaneSkin> planeSkins;
    [SerializeField] private Transform visual;

    #region Anim
    [SpineAnimation] public string idle;
    [SpineAnimation] public string upgrade;
    [SpineAnimation] public string idle_left;
    [SpineAnimation] public string idle_right;
    [SpineAnimation] public string lean_left;
    [SpineAnimation] public string lean_right;
    
    [Header("Anim")] public SkeletonAnimation animController;
    private Spine.AnimationState animState;
    #endregion


    public static PlaneController Instance
	{
		get;
		private set;
	}

    private void Awake()
    {
        basicShootHolder.gameObject.SetActive(false);
        Instance = this;
        GetComponent<CharacterStatComponent>().SetUnitType(UnitType.Player);
    }

    private void Start()
    {
        StartCoroutine(ApplySettings());
		UpdatePlayZone();
        genEnemy = GameObject.FindGameObjectWithTag("GenEnemy");
        //UpdateAtkPartern(PlaneAttackPartern.Twist);
        animState = animController.AnimationState;
        /*healthManager.Init(characterStats);
        if (GameServiceManager.Instance.isResumeGame && Manager.Instance.saveData != null)
        {
            Debug.Log($"OnStatsChanged Set Heath 1");
            healthManager.configuration.SetHealth(Manager.Instance.saveData.hp);
        }
        else if (!GameServiceManager.Instance.isResumeGame && Manager.Instance.saveData != null)
        {
            Manager.Instance.saveData.hp = healthManager.configuration.currentHealth;
            Manager.Instance.playerDataVariable.SaveBattleData(Manager.Instance.saveData);
        }
        StartCoroutine(InitHealth());*/
        //hPPlaneManager = GetComponentInChildren<HPPlaneManager>();
    }

    public bool delayInitData = false; //stop init to setup data
    private IEnumerator InitHealth()
    {
        yield return new WaitUntil(() => !delayInitData);
        if (GameServiceManager.Instance.isResumeGame) yield break;
        yield return new WaitUntil(() => Manager.Instance.saveData != null);
        Manager.Instance.saveData.hp = healthManager.configuration.maxHealth;
        Manager.Instance.playerDataVariable.SaveBattleData(Manager.Instance.saveData);
    }
   
    public void UpdatePlayZone()
    {
		Vector3 vector = Camera.main.ScreenToWorldPoint(new Vector3(Screen.height, 0f, 0f));
		float x = vector.x;
		Vector3 vector2 = Camera.main.ScreenToWorldPoint(new Vector3(0f, 0f, 0f));
		height = x - vector2.x;
		Vector3 vector3 = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, 0f, 0f));
		float x2 = vector3.x;
		Vector3 vector4 = Camera.main.ScreenToWorldPoint(new Vector3(0f, 0f, 0f));
		width = x2 - vector4.x;
	}

    private void OnEnable()
    {
        RemoveEvents();

        if (healthManager != null)
		{
			healthManager.hit += OnHited;
			healthManager.died += OnDie;
            healthManager.configuration.healthChanged += PlaneHpChange;
        }
		MessageDispatcher.AddListener(EventsMessages.ON_ENEMY_DIE, OnEnemyDie);
		actionPlaneDie += ActionPlaneDie;
        planeDataVariable.AddListener(OnDataChanged);
        OnDataChanged();
    }



    private void OnDisable()
	{
        planeDataVariable.RemoveListener(OnDataChanged);
		if(!Manager.Instance.isEndGame)
		{
			return;
		}
        RemoveEvents();
        RemoveAllEffect();
	}

    private void RemoveEvents()
    {
        MessageDispatcher.RemoveListener(EventsMessages.ON_ENEMY_DIE, OnEnemyDie);
        if (healthManager != null)
        {
            healthManager.hit -= OnHited;
            healthManager.died -= OnDie;
            healthManager.configuration.healthChanged -= PlaneHpChange;
        }
        actionPlaneDie = null;
    }

    private void Update()
    {
        /*if (isCountDown)
        {
            //UIManager.Instance.ActiveCountDownItem(1f - (Time.time - startTime) / timeItemActive);
            if (Time.time - startTime >= timeItemActive)
            {
                isCountDown = false;
                Reset();
            }
        }
        if (isAimCountDown)
        {
            //UIManager.Instance.ActiveCountDownAim(1f - (Time.time - AimstartTime) / AimtimeItemActive);
            if (Time.time - AimstartTime >= AimtimeItemActive)
            {
                isAimCountDown = false;
                ResetAim();
            }
        }
        if (isDantoaCountDown)
        {
            //UIManager.Instance.ActiveCountDownDantoa(1f - (Time.time - DantoastartTime) / DantoatimeItemActive);
            if (Time.time - DantoastartTime >= DantoatimeItemActive)
            {
                isDantoaCountDown = false;
                ResetDantoa();
            }
        }
        if (isLaserCountDown)
        {
            //UIManager.Instance.ActiveCountDownLaser(1f - (Time.time - LaserstartTime) / LasertimeItemActive);
            if (Time.time - LaserstartTime >= LasertimeItemActive)
            {
                isLaserCountDown = false;
                ResetLaser();
            }
        }
        if (isShieldCountDown)
        {
            //UIManager.Instance.ActiveCountDownShield(1f - (Time.time - ShieldstartTime) / ShieldtimeItemActive);
            if (Time.time - ShieldstartTime >= ShieldtimeItemActive)
            {
                isShieldCountDown = false;
                ResetShield();
            }
        }
        if (isMagnetCountDown)
        {
            //UIManager.Instance.ActiveCountDownMagnet(1f - (Time.time - MagnetstartTime) / MagnettimeItemActive);
            if (Time.time - MagnetstartTime >= MagnettimeItemActive)
            {
                isMagnetCountDown = false;
                ResetMagnet();
            }
        }*/
        if (!Manager.Instance.isEndGame)
        {
            switch (DataPlayer.alldata.moveMode) //Chien
            {
                case 0:
                    MoveOnModeDirect();
                    break;
                case 1:
                    MoveOnModeTouch();
                    break;
            }
            //UIManager.Instance.SetScorePlayPanel();
        }
        if (Input.GetMouseButtonUp(0))
        {
            animState.SetAnimation(0, idle, true);
        }
    }

    /*private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag.Equals("EnemyBullet"))
        {
            float power = 1;
            if (collision.TryGetComponent(out UbhBullet bullet))
            {
                power = bullet.Power;
                bullet.HitTarget(this);
            }
            else
            {
                OnHit(power);
                UbhObjectPool.ReleaseGameObjectProxy(collision.gameObject);
            }
        }

        if (collision.tag.Equals("Enemy"))
        {
            float power = 1;
            //OnHit(collision.GetComponent<EnemyController>()._Hp / 10f + 1f);
            if (collision.TryGetComponent(out UbhBullet bullet))
            {
                power = bullet.Power;
            }

            OnHit(power);
            collision.gameObject.GetComponent<EnemyController>()?.HitEnemy(crashDamage);
        }

        if (collision.tag.Equals("Coin"))
        {
            MMEventManager.TriggerEvent(new LootItem()
            {
                item = collision.gameObject
            });
        }
    }*/
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag.Equals("Coin"))
        {
            MMEventManager.TriggerEvent(new LootItem()
            {
                item = collision.gameObject
            });
        }
    }

    private void MoveOnModeDirect()
    {
        if (EventSystem.current.currentSelectedGameObject == null && Input.GetMouseButton(0) && canController)
        {
            Camera main = Camera.main;
            Vector3 mousePosition = UnityEngine.Input.mousePosition;
            float x = mousePosition.x;
            Vector3 mousePosition2 = UnityEngine.Input.mousePosition;
            Vector2 a = main.ScreenToWorldPoint(new Vector2(x, mousePosition2.y));
            if (a.x < (0f - width) / 2f + 0.25f)
            {
                a.x = (0f - width) / 2f + 0.25f;
            }

            if (a.x > (0f - width) / 2f + 0.25f && a.x < -0.25f)
            {
                if (!turning)
                {
                    turning = true;
                    animState.SetAnimation(0, lean_left, false);
                    animState.AddAnimation(0, idle_left, true, 0);
                }
            }

            if (a.x > -0.25f && a.x < 0.25f)
            {
                turning = false;
            }

            if (a.x < width / 2f + 0.25f && a.x > 0.25f)
            {
                if (!turning)
                {
                    turning = true;
                    animState.SetAnimation(0, lean_right, false);
                    animState.AddAnimation(0, idle_right, true, 0);
                    //Instantiate(chainLightning, transform.position, Quaternion.identity);
                }
            }

            if (a.x > width / 2f - 0.25f)
            {
                a.x = width / 2f - 0.25f;
            }
            if (a.y < (0f - height) / 2f)
            {
                a.y = (0f - height) / 2f;
            }
            if (a.y > height / 2f - 2f)
            {
                a.y = height / 2f - 2f;
            }
            Ray ray = Camera.main.ScreenPointToRay(UnityEngine.Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hitInfo) && hitInfo.collider != null)
            {
                base.transform.position = Vector2.Lerp(base.transform.position, a + new Vector2(0f, distanceToHand), (float)speedMove * Time.deltaTime);
            }
        }
    }

    private void MoveOnModeTouch()
    {
        if (Input.GetMouseButton(0) && canController)
        {
            if (!(EventSystem.current.currentSelectedGameObject == null))
            {
                return;
            }
            if (!isClick)
            {
                Camera main = Camera.main;
                Vector3 mousePosition = UnityEngine.Input.mousePosition;
                float x = mousePosition.x;
                Vector3 mousePosition2 = UnityEngine.Input.mousePosition;
                tPos1 = main.ScreenToWorldPoint(new Vector2(x, mousePosition2.y));
                playerPosBeforeClicked = base.transform.position;
                isClick = true;
                return;
            }
            Camera main2 = Camera.main;
            Vector3 mousePosition3 = UnityEngine.Input.mousePosition;
            float x2 = mousePosition3.x;
            Vector3 mousePosition4 = UnityEngine.Input.mousePosition;
            tPos2 = main2.ScreenToWorldPoint(new Vector2(x2, mousePosition4.y));
            Vector3 position = new Vector3(playerPosBeforeClicked.x - tPos1.x + tPos2.x, playerPosBeforeClicked.y - tPos1.y + tPos2.y, playerPosBeforeClicked.z);
			if (position.x < (0f - width) / 2f + 0.5f)
            {
                position.x = (0f - width) / 2f + 0.5f;
            }
            if (position.x > (0f - width) / 2f + 0.25f && position.x < -0.25f)
            {
                if (!turning)
                {
                    turning = true;
                    animState.SetAnimation(0, lean_left, false);
                    animState.AddAnimation(0, idle_left, true,0);
                }

            }
			if (position.x > -0.25f && position.x < 0.25f)
			{
				turning = false;
			}
            if (position.x < width / 2f + 0.25f && position.x > 0.25f)
            {
                if (!turning)
                {
                    turning = true;
                    animState.SetAnimation(0, lean_right, false);
                    animState.AddAnimation(0, idle_right, true, 0);
                    //Instantiate(chainLightning, transform.position, Quaternion.identity);
                }
            }
            if (position.x > width / 2f - 0.5f)
            {
                position.x = width / 2f - 0.5f;
            }
            if (position.y < (0f - height) / 2f + 0.75f)
            {
                position.y = (0f - height) / 2f + 0.75f;
            }
            if (position.y > height / 2f - 1f)
            {
                position.y = height / 2f - 1f;
            }
            base.transform.position = position;
        }
        else
        {
            isClick = false;
        }
    }

    public void AddHP()
    {
        //hPPlaneManager.Show();
        preHP = HPmax;
        hPPlaneManager.SetValueHealthBar(1f);
    }


    private const int maxLevel = 99;

    public IntVariable mainShotLevel;
    public void AddUpLvItem()
    {
        lv++;
        if (lv > maxLevel)
        {
            lv = maxLevel;
        }
        else
        {
            
        }
        //SetShoot();
        mainShotLevel.Value = lv;
        if (atkParternController != null) atkParternController.UpdateLevel(lv);
        else SetShootMainOrAttackPattern();
    }

    public void AddCoin(int money)
    {
        coin += money;
    }

    public void AddAimItem()
    {
        isAim = true;
    }

    public void AddSpreadBulletItem()
    {
        GameObject[] lvPlayers = LvPlayers;
        foreach (GameObject gameObject in lvPlayers)
        {
            if (!gameObject.tag.Equals("Particles"))
            {
                gameObject.SetActive(value: false);
            }
        }
        bulletSpread.SetActive(value: true);
        bulletSpread.GetComponent<UbhShotCtrl>().StartShotRoutine();
    }

    public void AddBoom()
    {
        //boomItem.SetActive(value: true);
    }

    public void AddLaser()
    {
        GameObject[] lvPlayers = LvPlayers;
        foreach (GameObject gameObject in lvPlayers)
        {
            if (!gameObject.tag.Equals("Particles"))
            {
                gameObject.SetActive(value: false);
            }
        }
        laser.SetActive(value: true);
    }

    public void ActiveBoom()
    {
        _ExplosionBoom.Spawn(objectPool, objectPool.position);
        boomItem.GetComponentInParent<AudioSource>().Play();
        boomItem.SetActive(value: false);
        EnemyController[] componentsInChildren = genEnemy.GetComponentsInChildren<EnemyController>();
        EnemyController[] array = componentsInChildren;
        foreach (EnemyController enemyController in array)
        {
            //enemyController.HitEnemy(10f);
        }
    }

    public void SetShoot(bool canShoot = true)
    {
        PlaneData.canShoot = canShoot;
        // characterStats.ForceRaiseEndLife(); //raise event for all current bullet of player destroy
        SetShootMainOrAttackPattern(canShoot);
        SetShootAbilities(canShoot);
    }

    public void SetShootAbilities(bool canShoot = true)
    {
        foreach (var abi in abilityShooterControllers)
        {
            abi.RuntimeController.Active = canShoot;
        }
    }

    [Required]
    public Transform basicShootHolder;

    [HideInInspector]
    public bool allowBasicShoot = false;

    public BoolVariable basicShotStateVar;

    public IntVariable planeSkinIndex;
    //basic shoot or attack pattern
    public void SetShootMainOrAttackPattern(bool canShoot = true)
    {
        //Debug.Log($"SetShootMainOrAttackPattern {canShoot}");
        basicShotStateVar.Value = canShoot;
        planeSkinIndex.Value = planeSkins.FindIndex(s => s.gameObject.activeSelf);
        if (atkParternController == null)
        {
            atkParternController = planeSkins[planeSkinIndex.Value].atkParternController;
        }
        if (!allowBasicShoot)
        {
            basicShootHolder.gameObject.SetActive(false);
            if(atkParternController!=null) atkParternController.gameObject.SetActive(false);
            return;
        }
        if (!basicShootHolder.gameObject.activeSelf && canShoot)
        {
            //basicShootHolder.gameObject.SetActive(true);
        }
        if (atkParternController != null)
        {
            atkParternController.SetShoot(false);
            atkParternController.SetShoot(canShoot);
            return;
        }

        foreach (var s in basicShootHolder.GetComponentsInChildren<UbhShotCtrl>())
        {
            if (canShoot)
            {
                s.StartShotRoutine();
            }
            else s.StopShotRoutine();
        }
    }
    //public void SetShield()
    //{
    //    if (isShield)
    //    {
    //        shield.SetActive(value: true);
    //    }
    //    else
    //    {
    //        shield.SetActive(value: false);
    //    }
    //}

    public void OnHit(float power)
    {
        /*
        VibrationManager.instance.VibrationLight();
        // power = 0f;
        if (!isShield)
        {
            anim.SetTrigger("isDamage");
            base.gameObject.GetComponent<ShakeCamera>().Shake(0.1f, 0.1f);
            preHP -= power;

            hPPlaneManager.SetValueHealthBar(preHP / HPmax);

            if (preHP <= 0f)
            {
                Die();
                Manager.Instance.isEndGame = true;
            }

            Manager.Instance.saveData.hp = preHP;
        }*/
    }

    public void OnHit(DamageCalculator.DamageResult damageResult)
    {
		Debug.Log("hit");
    }

    public void OnHited(DamageCalculator.DamageResult damageResult)
    {
        Debug.Log("TakeDamage");
        SoundManager.FastPlaySound(AudioConstant.PLAYERHURT_SFX);
        anim.SetTrigger("isDamage");
        base.gameObject.GetComponent<ShakeCamera>().Shake(0.1f, 0.1f);
        hPPlaneManager.SetValueHealthBar(healthManager.configuration.currentHealth / healthManager.configuration.maxHealth);

        Manager.Instance.saveData.hp = healthManager.configuration.currentHealth;
        MMEventManager.TriggerEvent(new PlayerDamagedEvent()
        {
            enemy = damageResult.caster.GetRoot().GetComponent<EnemyController>()?.EnemyData.name ?? "Unknown"
        });
		
		if (VibrationManager.instance != null) VibrationManager.instance.VibrationLight();
	}
    private UnityAction<GameObject> OnEndLifeGO;
    public void RegisterOnEndLife(UnityAction<GameObject> action)
    {
        OnEndLifeGO += action;
    }

    public void UnRegisterOnEndLife(UnityAction<GameObject> action)
    {
        OnEndLifeGO -= action;
    }
    public void OnDie(HealthManager health)
    {
        if (Manager.Instance.isEndGame == true) return;
        SetControllPlayer(false);
		Die();
		Manager.Instance.isEndGame = true;
	}

	public void Die()
	{
        this.gameObject.SetActive(false);
		UnityEngine.Object.Instantiate(_ExplosionPrefab, base.transform.position, Quaternion.identity);
		GameManager.Instance.ChangeTimeScaleRealtime(Manager.Instance.commonConfigSO.timeScalePlayerDie, Manager.Instance.commonConfigSO.timeDelayPlayerDie, actionPlaneDie);

	}
	private void ActionPlaneDie()
	{
        base.gameObject.SetActive(value: false);

        if(Manager.Instance.saveData.canRevive && Manager.Instance.playerDataVariable.Value.allowRevive )
        //if(Manager.Instance.playerDataVariable.Value.saveLevelData.canRevive)
        {
            UIManager.Instance.ShowRevivePanel();
        }    
        else
        {
            UIManager.Instance.OnGameOver();
        }    
    }
    
    public void OnRevive()
    {
        Manager.Instance.isEndGame = false;
        base.gameObject.SetActive(value: true);
        base.transform.position = pointBornPlayer.position;
        healthManager.Revive();
        SetControllPlayer(true);
        // isAim = false;
        // canController = true;
        // SetShoot();
        // if (laser.activeSelf)
        // {
        //     laser.GetComponent<LaserBeam>().Reset();
        //     laser.SetActive(value: false);
        // }
        // bulletSpread.SetActive(value: false);
        hPPlaneManager.SetValueHealthBar(1f);
        Manager.Instance.saveData.hp = healthManager.configuration.currentHealth;

    }    
    public void HoiSinh(bool param)
	{
		if (param)
		{
			Manager.Instance.isEndGame = false;
			//Manager.isShowVideo = true;
			Time.timeScale = 1f;
			//UIManager.Instance.gameOverPanel.SetActive(value: false);
			base.gameObject.SetActive(value: true);
			base.transform.position = pointBornPlayer.position;
			/*if (PlayerPrefs.GetInt("Mode") == 0)
			{
				HPmax = 10f;
			}
			else
			{
				HPmax = 1f;
			}*/
			healthManager.configuration.Init();
            isAim = false;
            canController = true;
            SetShoot();
            //boomItem.SetActive(value: false);
            //UIManager.Instance.OnContinueGame();

            if (laser.activeSelf)
            {
                laser.GetComponent<LaserBeam>().Reset();
                laser.SetActive(value: false);
            }

            bulletSpread.SetActive(value: false);
            //hPPlaneManager.Show();
            hPPlaneManager.SetValueHealthBar(1f);
			Manager.Instance.saveData.hp = healthManager.configuration.currentHealth;
        }
    }

    public void OnStart()
    {
        hPPlaneManager.Show();
        GameServiceManager.Instance.StartCoroutine(CorouStart());
    }

    private bool _isInit;
    private void OnDataChanged()
    {
        if (!_isInit)
        {
            preHP = HPmax;
            lv = 0;
            mainShotLevel.Value = lv;
            isAim = false;
        }
        var data = planeDataVariable.Value;
        ShowHealthbar(data.showHealth);
        canController = data.canController;
        SetShoot(data.canShoot);

        //boomItem.SetActive(value: false);
        if (laser.activeSelf)
        {
            laser.GetComponent<LaserBeam>().Reset();
            laser.SetActive(value: false);
        }
        bulletSpread.SetActive(value: false);
        
        //setup base stats
        if (data.statSo != null)
        {
            CharacterStatsRaw.statSettings = data.statSo;
        }
        CharacterStatsRaw.statModifiers.Clear();
        foreach (var m in data.statModifiers)
        {
            CharacterStatsRaw.statModifiers.Add(m.Clone());
        }
        CharacterStatsRaw.ForceRefresh();
        
        healthManager.Init(characterStats);
        healthManager.configuration.SetHealth(data.currentHealth > 0? data.currentHealth : healthManager.configuration.maxHealth);
        //UIManager.Instance.DeactiveCountDownItem();
        //UIManager.Instance.SetScorePlayPanel();
        /*if(GameServiceManager.Instance.isResumeGame && Manager.Instance.saveData != null)
        {
            var hp = Manager.Instance.saveData.hp;
            healthManager.configuration.SetHealth( hp > 0 ? hp : healthManager.configuration.maxHealth );
        } else if(!GameServiceManager.Instance.isResumeGame && Manager.Instance.saveData != null)
        {
            Manager.Instance.saveData.hp = healthManager.configuration.currentHealth;
            Manager.Instance.playerDataVariable.SaveBattleData(Manager.Instance.saveData);
        }*/
        
        //hPPlaneManager.Show();
        hPPlaneManager.SetValueHealthBar(healthManager.configuration.currentHealth / healthManager.configuration.maxHealth);
        _isInit = true;
    }
    private IEnumerator CorouStart()
    {
        yield return new WaitUntil(() => _isLoadSettingsDone);
        /*preHP = HPmax;
        lv = 0;
        mainShotLevel.Value = lv;
        isAim = false;
        canController = true;
        SetShoot();

        //boomItem.SetActive(value: false);
        if (laser.activeSelf)
        {
            laser.GetComponent<LaserBeam>().Reset();
            laser.SetActive(value: false);
        }
        bulletSpread.SetActive(value: false);
        healthManager.Init(characterStats);
        //UIManager.Instance.DeactiveCountDownItem();
        //UIManager.Instance.SetScorePlayPanel();
        if(GameServiceManager.Instance.isResumeGame && Manager.Instance.saveData != null)
        {
            var hp = Manager.Instance.saveData.hp;
			healthManager.configuration.SetHealth( hp > 0 ? hp : healthManager.configuration.maxHealth );
		} else if(!GameServiceManager.Instance.isResumeGame && Manager.Instance.saveData != null)
		{
			Manager.Instance.saveData.hp = healthManager.configuration.currentHealth;
            Manager.Instance.playerDataVariable.SaveBattleData(Manager.Instance.saveData);
        }
        
        //hPPlaneManager.Show();
		hPPlaneManager.SetValueHealthBar(healthManager.configuration.currentHealth / healthManager.configuration.maxHealth);*/
    }

   

    public void ResetAim()
    {
        //UIManager.Instance.DeactiveCountDownAim();
        isAim = false;
        SetShoot();
    }

    public void ResetDantoa()
    {
        //UIManager.Instance.DeactiveCountDownDantoa();
        bulletSpread.SetActive(value: false);
        SetShoot();
    }

    public void ResetLaser()
    {
        //UIManager.Instance.DeactiveCountDownLaser();
        if (laser.activeSelf)
        {
            laser.GetComponent<LaserBeam>().Reset();
            laser.SetActive(value: false);
        }
        SetShoot();
    }

  

    public void ResetMagnet()
    {
        //UIManager.Instance.DeactiveCountDownMagnet();
    }

    public void SetControllPlayer(bool enable = true)
    {
        PlaneData.canController = enable;
        canController = enable;
        SetShoot(enable);
    }

    public int GetPlaneLevel()
    {
        return lv;
    }

    public void UpdateAtkPartern(PlaneAttackPartern partern = PlaneAttackPartern.undefined)
    {
        SetShootMainOrAttackPattern(false);
        planeATKPartern = partern;
        GameObject applyPartern;
        switch (planeATKPartern)
        {
            case PlaneAttackPartern.Spread:
                applyPartern = spreadPartern;
                break;
            case PlaneAttackPartern.Twist:
                applyPartern = twistPartern;
                break;
            case PlaneAttackPartern.Crossing:
                applyPartern = crossingPartern;
                break;
            default:
                applyPartern = twistPartern;
                break;
        }

        GameObject[] lvPlayers = LvPlayers;
        foreach (GameObject gameObject in lvPlayers)
        {
            if (!gameObject.tag.Equals("Particles"))
            {
                gameObject.SetActive(value: false);
            }
        }

        if (atkParternController == null)
        {
            var spreadObj = Instantiate(applyPartern, transform);
            atkParternController = spreadObj.GetComponent<AtkParternController>();
            atkParternController.SetShoot();
            foreach (var shot in spreadObj.GetComponentsInChildren<UbhShotCtrl>())
            {
                _damagers.RemoveAll(x => ReferenceEquals(x, shot));
                _damagers.Add(shot);
                shot.SetOwner(GetOwner());
            }
        }

        //lv = 4;
        atkParternController.UpdateLevel(lv);
        SetShootMainOrAttackPattern(true);
    }

    
    public void ApplyNewDamage(float newDamage)
    {
        outputDamage = newDamage;
        if (atkParternController != null)
        {
            foreach (var shot in atkParternController.GetComponentsInChildren<UbhShotCtrl>())
            {
                shot.Power = outputDamage;
            }
        }

        foreach (var ability in abilityShooterControllers)
        {
            ability.Refresh();
        }
    }
    public void RecoverHP()
    {
		if (healthManager.configuration.isAtMaxHealth) return;
		var recoverRate = Manager.Instance.recoverRate;
        if (recoverRate <= 0) return;
		var recoverHP = recoverRate * healthManager.configuration.maxHealth;
		healthManager.configuration.IncreaseHealth(recoverHP);
    }

    private void OnEnemyDie(IMessage rMessage)
    {
        RecoverHP();
    }

    private void PlaneHpChange(HealthChangeInfo obj)
    {
        if (obj.oldHealth > obj.newHealth) return; // recover only
        //hPPlaneManager.Show();
        ShowHpBarValue();
    }

    [Button]
    private void ShowHpBarValue()
    {
        hPPlaneManager.SetValueHealthBar(healthManager.configuration.currentHealth / healthManager.configuration.maxHealth);
        // Manager.Instance.saveData.hp = healthManager.configuration.currentHealth;
    }

    public void ShowHealthbar(bool isShow)
    {
        hPPlaneManager.gameObject.SetActive(isShow);
    }    

    public void ShowExhaust(bool isShow)
    {
        foreach(PlaneSkin planeSkin in planeSkins)
        {
            planeSkin.ShowExhaust(isShow);
        }
    }

    public void ChangeExhaust(float targetValue,float time)
    {
        GetComponentInChildren<ParticleController>().SetDurationAnimate(time);
        GetComponentInChildren<ParticleController>().ChangeStartSpeed(targetValue);
    }

    private IEnumerator ApplySettings()
    {
        yield return new WaitUntil(() => GameServiceManager.Instance.planeSettings != null);
        var settings = GameServiceManager.Instance.planeSettings;
        crashDamage = settings.crashDamage;
        outputDamage = settings.baseDamage;
        var enemySettings = GameServiceManager.Instance.enemySettings;
        enemyDmg = enemySettings.baseDamage;

        var atkParternSettings = GameServiceManager.Instance.atkParternSettings;
        GameObject[] lvPlayers = LvPlayers;
        foreach (GameObject gameObject in lvPlayers)
        {
            UbhShotCtrl[] componentsInChildren = gameObject.GetComponentsInChildren<UbhShotCtrl>();
            UbhShotCtrl[] array = componentsInChildren;
            foreach (UbhShotCtrl ubhShotCtrl in array)
            {
                ubhShotCtrl._ShotList[0]._AfterDelay = atkParternSettings.fireRateNormal;
            }
        }
        _isLoadSettingsDone = true;
    }

    public Vector3 GetPlanePosition()
    {
        return transform.position;
    }
    public CharacterStatComponent GetOwner()
	{
		return characterStats;
	}

    public void SetOwner(CharacterStatComponent characterStatComponent)
    {
        if (characterStats == characterStatComponent) return;
        if (characterStats != null && characterStats is CharacterStatComponentAgent ownerAgent && ownerAgent.gameObject == gameObject)
        {
            ownerAgent.SetParent(characterStatComponent);
        }
        else
        {
            // if (characterStats != null)
            // {
            //     characterStats.OnStatChanged -= OnStatChanged;
            // }

            characterStats = characterStatComponent;
            OnNewOwner();
        }
        // Debug.LogError("Plane should not has owner");
    }


    private void OnNewOwner()
    {
        healthManager.Init(characterStats);
        UpdateOwnerAllDamagers();
    }

    private List<IBaseUseItemController> effectControllers = new();
	public void AddUseItemController(IBaseUseItemController controller)
    {
        var exists = effectControllers.FirstOrDefault(x => x.IsSame(controller));
        if (exists!=null && exists is IEffectStack effectStack)
        {
            effectStack.DoStack(controller as IEffectStack);
            return;
        }

        if (!exists?.isSingleton() ?? true)
        {
            effectControllers.Add(controller);
            controller.OnStart();
        }
	}

	private void RemoveAllEffect()
	{
		foreach (var effect in effectControllers)
		{
			effect.OnDestroy();
		}
		effectControllers.Clear();
	}

    #region ability shooter

    [BoxGroup("Abilities")]
    [ReadOnly]
    public List<AbilityShooterController> abilityShooterControllers = new();
    [BoxGroup("Abilities")]
    [SerializeField] private Transform abilitiesHolder;
    public Transform AbilitiesHolder=> abilitiesHolder ? abilitiesHolder : transform;
    public void ApplyAbility(AbilityShooterInitConfig applyAbility, AbilityUpgrade upgrade)
    {
        var existsAbility = abilityShooterControllers.FirstOrDefault(x => x.idAbility == applyAbility.idAbility);
        if (existsAbility != null && upgrade!=null)
        {
            existsAbility.UpgradeLevel(upgrade);
        }
        else
        {
            var newController = applyAbility.abilityShooterController.Clone();
            newController.idAbility = applyAbility.idAbility;
            abilityShooterControllers.Add(newController);
            newController.Init(this);
        }
    }

    public void RemoveAbility(AbilityShooterInitConfig applyAbility)
    {
        var existsAbility = abilityShooterControllers.FirstOrDefault(x => x.idAbility == applyAbility.idAbility);
        if (existsAbility != null )
        {
            abilityShooterControllers.Remove(existsAbility);
            existsAbility.Destroy();
        } 
    }
    
    public Transform GetTransformHolder()
    {
        return AbilitiesHolder;
    }

    public CharacterStatComponent GetCharacterStats()
    {
        return GetOwner();
    }
    #endregion

    public float GetCurrentDamage()
    {
        return outputDamage;
    }

    public CharacterStatComponent GetCharacterStatComponent()
    {
        return characterStats;
    }

    private float timeScaleMotherShip = 1f;
    public void SetAnimUpgrade()
    {
        if(DataPlayer.alldata.firstTimeMotherShip)
        {
            timeScaleMotherShip = 1f;
        }  
        else
        {
            timeScaleMotherShip = GameConst.TIMESCALE_MOTHERSHIP_FAST;
        }    
        animState.ClearTrack(0);
        var trackEntry = animState.SetAnimation(0, upgrade, false);
        trackEntry.TimeScale = timeScaleMotherShip;    
        trackEntry = animState.AddAnimation(0, idle, true, 0);
    }    

    public void NotHitEndWave(bool value)
    {
        immortalManager.endWave = value;
    }    


    public Transform GetVisualTransform()
    {
        return visual;
    }    

    public void ChangePlaneSkin()
    {
#if ENABLE_CHEAT
        Debug.Log("ChangePlaneSkin");
        var planeIndex = planeSkinIndex.Value + 1;
        if (planeIndex >= planeSkins.Count) planeIndex = 0;
        planeSkinIndex.Value = planeIndex;
        for(var i = 0; i < planeSkins.Count; i++)
        {
            var plane = planeSkins[i];
            plane.gameObject.SetActive(false);
            if(i == planeSkinIndex.Value)
            {
                plane.gameObject.SetActive(true);
            }
        }
        SetShoot();
#endif
    }

    public void RecoverFromBlind()
    {
        if (planeStateMachine.CurrentState == "Blind") return;
        StartCoroutine(BlindCD());
    }

    private IEnumerator BlindCD()
    {
        yield return new WaitForSeconds(blindDuration);
        planeStateMachine.ForceEnterState("Normal");
    }
}

[System.Serializable]
public struct LootItem
{
    public GameObject item;
}

[System.Serializable]
public class PlayerDamagedEvent
{
    public string enemy;
}