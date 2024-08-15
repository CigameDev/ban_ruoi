using com.ootii.Messages;
using Game02ToolEditor;
using MoreMountains.Tools;
using ScriptableObjectArchitecture;
using Sirenix.Serialization;
using SpaceShip.Core;
using SpaceShip.SO_Data;
using SpaceShip.UI;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Manager : MonoBehaviour, MMEventListener<SelectCardEventData>, MMEventListener<SelectCardNeedEvo>
{
    public GamePlayConfig gamePlayConfig;
    public static bool isShowVideo;

    public const string url = "https://play.google.com/store/apps/details?id=";

    public int UpgradeLevel = 1;

    public bool isEndGame;

    [Header("Ability Categories")]
    [SerializeField]
    private CategoryPowerUp powerUpCategory;

    [SerializeField] private WeaponEffectManager weaponEffectManager;

    [HideInInspector] public float baseDamage { get; private set; }

    [HideInInspector] public float dmgMultiple { get; private set; }

    [HideInInspector] public float baseCritRate { get; private set; }

    [HideInInspector] public float baseCritDamageMultiple { get; private set; }

    [HideInInspector] public float atkSpeedMultiple { get; private set; }

    [HideInInspector] public float recoverRate = 0f;

    #region List Ability
    public WeaponAttackSO weaponAttackSO;

    public List<AbilityItem> listAbilities;

    private List<AbilityItem> threeAbilities = new();

    private List<AbilityItem> poolLow = new();

    private List<AbilityItem> poolMedium = new();

    private List<AbilityItem> poolHigh = new();

    private List<AbilityItem> poolHighest = new();

    private List<AbilityItem> selectedAbilities = new();

    private List<AbilityItem> shooterAbilities = new();

    private List<AbilityItem> passiveAbilities = new();

    private List<AbilityItem> shooterAbiOwned = new();
    public List<AbilityItem> ShooterAbiOwned => shooterAbiOwned;

    private List<AbilityItem> passiveAbiOwned = new();

    public List<AbilityItem> PassiveAbiOwned => passiveAbiOwned;

    private List<AbilityItem> motherShipAbi = new();

    private List<AbilityItem> motherShipAbiRepeat = new();

    private List<AbilityItem> listAtkParterns = new();
    #endregion

    private System.Random rand = new();

    private System.Random randomInPool = new();


    private List<int> cacheAbilities = new();

    private int roll;

    private string file = "planedata.txt";

    public IDataManager dataManagerJson;

    public SaveLevelData saveData = new();

    public PlayerDataVariable playerDataVariable;


    [SerializeField] private ValueConfigRandomAbility valueConfigRandomAbility;
    [SerializeField] private EnergySO energySO;
    [SerializeField] private GameObject spreadImpackEnemyVfx;
    [SerializeField] private GameObject twistImpackEnemyVfx;
    [SerializeField] private GameObject crossingImpackEnemyVfx;
    public GameObject curentImpackEnemyVfx; //default
    public CommonConfigSO commonConfigSO;

    public static Manager Instance { get; private set; }
    public int currentEnemyDie { get; internal set; }
    public int levelUpNumb;

    private List<int> idsCache = new();//10 15 20
    private List<int> idSpecial = new();
    private BaseItem energyItem;
    private Inventory inventory;

    #region Ability Modifiers
    public float rateShield { get; set; } = 1f;
    public float timeActiveShield { get; set; } = 5f;
    public float timeCooldownShield { get; set; } = 6f;
    public bool planeHasShield { get; set; } = false;

    public List<IReward> rewardDrop = new();

    #endregion



    private void Awake()
    {
        Instance = this;
        dataManagerJson = new JsonDB(file);
        inventory = playerDataVariable.Value.inventory;
        energyItem = GameDatabase.Instance.energyItem;
    }

    private void Start()
    {
        Load();

        GameServiceManager.Instance.isPlaying = true;
        StartCoroutine(LoadData());
        StartCoroutine(LoadTalent());
        StartCoroutine("ApplySettings");
        Input.multiTouchEnabled = false;
        AudioListener.volume = PlayerPrefs.GetFloat("Audio");
        var abilities = Resources.Load<ListAbilities>("ListAbilities");
        if (abilities != null)
        {
            listAbilities = abilities.listAbilities.GetRange(10, abilities.listAbilities.Count - 10);
            foreach (var abi in listAbilities)
            {
                //thangtt temp fix acquired
                abi.acquired = false;
                abi.upgrade = string.Empty;
            }

            listAtkParterns = abilities.listAbilities.GetRange(0, 10);
            listAtkParterns = listAtkParterns.FindAll(a => a.abilityTag == AbilityTags.AttackPartern);
            listAbilities = listAbilities.FindAll(a => a.id > 0);
            poolLow = listAbilities.FindAll(a => a.piority == AbilityPiority.Low);
            poolMedium = listAbilities.FindAll(a => a.piority == AbilityPiority.Medium);
            poolHigh = listAbilities.FindAll(a => a.piority == AbilityPiority.High);
            poolHighest = listAbilities.FindAll(a => a.piority == AbilityPiority.Highest);
            //shooterAbilities = listAbilities.FindAll(a => a.abilityTag == AbilityTags.Shooter);
            shooterAbilities = GetShooterAbilitiesExcludingWeaponIds();
            passiveAbilities = listAbilities.FindAll(a => a.abilityTag == AbilityTags.Passive);

            idSpecial = listAbilities.Where(abi => abi.abilityTag == AbilityTags.Special).Select(abi => abi.id).ToList();//id cua heal va increasegold

            motherShipAbi = listAbilities.FindAll(a => a.tag == "MotherShip");
            var expIncreaseAbi = motherShipAbi.FirstOrDefault(a => a.id == 53);
            if(expIncreaseAbi != null)
            {
                if (GameDatabase.Instance.ABTestEnabled)
                {
                    expIncreaseAbi.nameCodeI2 = "Increase level";
                }
                else
                {
                    expIncreaseAbi.nameCodeI2 = "Increase exp";
                }
            }
            
            GetMotherShipAbiRepeat();
        }

        baseDamage = 1f;
        //if (!GameServiceManager.Instance.isResumeGame)
        //{
        //    Manager.Instance.saveData.mapId = MapManager.Instance.GetCurrentMapId();
        //    Save();
        //    DataManager.Instance.currency.energyPoint -= energySO.energyPerPlay;
        //    DataManager.Instance.SaveData();
        //}



        UpdateAtkAbiOwned();
        UpdatePassiveAbiOwned();
        rewardDrop.Clear();
    }

    private List<AbilityItem> GetShooterAbilitiesExcludingWeaponIds()
    {
        List<int> weaponAbilityIds = weaponAttackSO.GetWeaponAbilityIds();

        return listAbilities
            .Where(a => a.abilityTag == AbilityTags.Shooter && !weaponAbilityIds.Contains(a.id))
            .ToList();
    }

    public void UpdateShooterAbilitiesStart(AbilityShooterItem abilityShooter)
    {
        if(abilityShooter == null) return;
        AbilityItem weaponAbility = listAbilities.FirstOrDefault(x => x.id == abilityShooter.idAbility);
        if(weaponAbility != null)
        {
            shooterAbilities.Add(weaponAbility);
            var conflictingAbility = weaponAttackSO.conflictingWeapons[abilityShooter];
            if (conflictingAbility != null)
            {
                var abi = shooterAbilities.FirstOrDefault(x => x.id == conflictingAbility.idAbility);
                if(abi != null)
                {
                    shooterAbilities.Remove(abi);
                }    
            }    
        }
        
    }    

    public bool IsAbilityIdInListShooter(int id)
    {
        foreach(var abilityShooter in shooterAbilities)
        {
            if (abilityShooter.id == id) return true;
        }
        return false;
    }

    public bool IsWeaponIDAbility(int idAbility)
    {
        return weaponAttackSO.IsWeaponId(idAbility);
    }    

    private void GetMotherShipAbiRepeat()
    {
        for (int i = 1; i < motherShipAbi.Count; i++)//bo qua phan tu dau tien
        {
            for (int j = 0; j < motherShipAbi[i].limit; j++)
            {
                motherShipAbiRepeat.Add(motherShipAbi[i]);
            }
        }
        motherShipAbiRepeat.Shuffle();//tron len
    }
    public void RemoveFirstAbiOfMotherShipAbiRepeat()
    {
        if (motherShipAbiRepeat.Count > 0)
        {
            motherShipAbiRepeat.RemoveAt(0);
        }
    }
    private void OnEnable()
    {
        MMEventManager.AddListener<SelectCardEventData>(this);
        MMEventManager.AddListener<SelectCardNeedEvo>(this);
        MessageDispatcher.AddListener(EventsMessages.WAVE_ENEMY_START, OnNewWaveStart);
        MessageDispatcher.AddListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
        GameDatabase.Instance.gameStateVariable.AddListener(OnGameStateChanged);
    }

    private float _waveTimePlay;
    private void OnGameStateChanged()
    {
        var gameState = GameDatabase.Instance.gameStateVariable.Value.curState;
        switch (gameState)
        {
            case GameState.WaveEnd:
                MMEventManager.TriggerEvent(new WaveClearEvent()
                {
                    stage = saveData.mapId,
                    wave = saveData.waveId,
                    time = Time.time - _waveTimePlay
                });
                // UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseAll();
                //UIManager.Instance.SetPlayerControll(false);
                PlaneController.Instance.NotHitEndWave(true);
                UIManager.Instance.ShowPauseButton(false);

                Debug.Log("wave end");
                break;

            case GameState.WaveStart:
                _waveTimePlay = Time.time;
                MMEventManager.TriggerEvent(new StartWave()
                {
                    stage = saveData.mapId,
                    wave = saveData.waveId
                });
                UIManager.Instance.SetPlayerControll(true);
                UIManager.Instance.ShowPauseButton(true);
                PlaneController.Instance.NotHitEndWave(false);
                //PlaneController.Instance.StartShield();

                Debug.Log("wave start");


                break;

            case GameState.PrePlay:
                //animate plane intro
                UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseAll();
                UIManager.Instance.SetPlayerControll(false);
                break;

            case GameState.StartPlay:
                //active gun player
                UIManager.Instance.SetPlayerControll(true);
                //PlaneController.Instance.StartShield();

                break;

            case GameState.Mothership:
                //animate mother ship support
                UbhSingletonMonoBehavior<UbhObjectPool>.Instance.ReleaseAll();
                UIManager.Instance.SetPlayerControll(false);
                MessageDispatcher.SendMessage(EventsMessages.PLAY_WAVE_MOTHRERSHIP, 1f);
                MessageDispatcher.SendMessage(EventsMessages.UN_ACTIVATE_SHIELD);//an shield di

                break;
            case GameState.SelectingAbility:

                break;
            case GameState.GameWin:
                //Not TakeDamage
                DataPlayer.alldata.lastBattleResult = 1;
                break;
            case GameState.GameLose:
                //Enemy Not TakeDamage
                DataPlayer.alldata.lastBattleResult = -1;
                break;

        }
    }

    private void OnDisable()
    {
        MMEventManager.RemoveListener<SelectCardEventData>(this);
        MMEventManager.RemoveListener<SelectCardNeedEvo>(this);
        MMEventManager.TriggerEvent(new GameManagerDisabledEvent());
        GameServiceManager.Instance.isPlaying = false;
        MessageDispatcher.RemoveListener(EventsMessages.WAVE_ENEMY_START, OnNewWaveStart);
        MessageDispatcher.RemoveListener(EventsMessages.PLAY_WAVE_END, OnWaveEnd);
        GameDatabase.Instance.gameStateVariable.RemoveListener(OnGameStateChanged);
    }

    private void OnDestroy()
    {
        // Save();
        GameServiceManager.Instance.isPlaying = false;
    }

    public static bool inGameBattle;
    public static bool IsPlaying => inGameBattle && GameServiceManager.Instance.isPlaying;
    private void OnWaveEnd(IMessage rmessage)
    {
        inGameBattle = false;
    }

    private void OnNewWaveStart(IMessage rmessage)
    {
        inGameBattle = true;
    }

    public int GetOwnedAbiAtkCount()
    {
        return selectedAbilities.Count(x => x.abilityTag == AbilityTags.Shooter);
    }

    public int GetOwnedAbiPassiveCount()
    {
        return passiveAbiOwned.Count;
    }

    public List<int> GetListAtkNotMax()//List ID Attack chua full va khong co trong idsCache
    {
        List<int> list = new List<int>();
        for (int i = 0; i < shooterAbilities.Count; i++)
        {
            //neu khong full va khong co trong idsCache
            if (CanShowAbility(shooterAbilities[i]) && !idsCache.Contains(shooterAbilities[i].id))
            {
                list.Add(shooterAbilities[i].id);
            }
        }
        list.Shuffle();
        return list;
    }
    public List<int> GetListPassiveNotMax()//List ID passive chua full va khong co trong idsCache
    {
        List<int> list = new List<int>();
        for (int i = 0; i < passiveAbilities.Count; i++)
        {
            //neu khong full va khong co trong idsCache
            if (CanShowAbility(passiveAbilities[i]) && !idsCache.Contains(passiveAbilities[i].id))
            {
                list.Add(passiveAbilities[i].id);
            }
        }
        list.Shuffle();
        return list;

    }
    public List<int> GetListAtkOwnedNotMax()//List ID atk da so huu nhung chua full va khong co trong idsCache
    {
        List<int> list = new List<int>();
        for (int i = 0; i < shooterAbiOwned.Count; i++)
        {
            //neu khong full va khong co trong idsCache
            if (CanShowAbility(shooterAbiOwned[i]) && !idsCache.Contains(shooterAbiOwned[i].id))
            {
                list.Add(shooterAbiOwned[i].id);
            }
        }
        list.Shuffle();
        return list;
    }
    public List<int> GetListPassiveOwnedNotMax()//List ID passive da so huu nhung chua full va khong co trong idsCache
    {
        List<int> list = new List<int>();
        for (int i = 0; i < passiveAbiOwned.Count; i++)
        {
            //neu khong full va khong co trong idsCache
            if (CanShowAbility(passiveAbiOwned[i]) && !idsCache.Contains(passiveAbiOwned[i].id))
            {
                list.Add(passiveAbiOwned[i].id);
            }
        }
        list.Shuffle();
        return list;
    }

    private List<int> RandomThreeIDAbi()
    {
        List<int> listAtkOwnNotFull = GetListAtkOwnedNotMax();
        List<int> listAtkNotFull = GetListAtkNotMax();
        List<int> listPassOwnNotFull = GetListPassiveOwnedNotMax();
        List<int> listPassNotFull = GetListPassiveNotMax();

        List<int> ids = new List<int>();

        int numberAtkAbiOwned = GetOwnedAbiAtkCount();
        int numberPassiveAbiOwned = passiveAbiOwned.Count;
        float numberLimitRandomAtkAbi = 1f;

        numberLimitRandomAtkAbi = valueConfigRandomAbility.GetValueConfig(numberAtkAbiOwned);
        double max = 1f;
        double min = 0f;

        for (int i = 0; i < 3; i++)
        {
            List<int> pool = new();
            double randomNumber = rand.NextDouble() * (max - min) + min;
            if (randomNumber < numberLimitRandomAtkAbi)
            {
                if (numberAtkAbiOwned < 4)
                {
                    pool = listAtkNotFull;
                }
                else
                {
                    if (listAtkOwnNotFull.Count == 0)
                    {
                        if (numberPassiveAbiOwned < 4)
                        {
                            pool = listPassNotFull;
                        }
                        else
                        {
                            pool = listPassOwnNotFull;
                        }
                    }
                    else
                    {
                        pool = listAtkOwnNotFull;
                    }
                }
            }
            else
            {
                if (numberPassiveAbiOwned < 4)
                {
                    pool = listPassNotFull;
                }
                else
                {
                    if (listPassOwnNotFull.Count == 0)
                    {
                        if (shooterAbiOwned.Count < 4)
                        {
                            pool = listAtkNotFull;
                        }
                        else
                        {
                            pool = listAtkOwnNotFull;
                        }
                    }
                    else
                    {
                        pool = listPassOwnNotFull;
                    }
                }
            }
            if (pool.Count == 0)
            {
                if (i == 0)
                {
                    ids.Add(idSpecial[0]);
                }
                else
                {
                    ids.Add(idSpecial[1]);
                }
            }
            else
            {
                ids.Add(pool.First());
                pool.RemoveAt(0);
            }
        }

        return ids;
    }
    public List<AbilityItem> GetThreeAbilities()
    {
        List<int> ids = RandomThreeIDAbi();
        List<AbilityItem> list = new List<AbilityItem>();
        for (int i = 0; i < ids.Count; i++)
        {
            AbilityItem abi = listAbilities.FirstOrDefault(x => x.id == ids[i]);
            //list.Add(abi);

            if (abi.abilityTag == AbilityTags.Special)
            {
                list.Add(abi);
            }
            else
            {
                bool isShooterUpgrade = false;
                if (abi.abilityTag == AbilityTags.Shooter)
                {
                    var abilityCheckSelect = GetSelectedAbilities().FirstOrDefault(x => x.id == abi.id);
                    var abilityConfig = abilityShooterConfig.GetAbilityShooterByID(abi.id);
                    isShooterUpgrade = abilityCheckSelect == null || abilityCheckSelect.GetUpgradeLevel() <
                        abilityConfig.abilityShooterController.abilityUpgradeConfigs.Count;
                }
                else if (abi.abilityTag == AbilityTags.Passive)
                {
                    var abilityCheckSelect = GetSelectedAbilities().FirstOrDefault(x => x.id == abi.id);
                    if (abilityCheckSelect != null)
                    {
                        abilityCheckSelect.GetUpgradeLevel();
                    }
                }

                //list.Add(abi);

                var selected = selectedAbilities.FindAll(a => a.id == abi.id);

                if (selected.Count == 0 || isShooterUpgrade || (abi.abilityTag == AbilityTags.Passive && selected.Count > 0 && abi.limit > 0 && selected.Count < abi.limit))
                {
                    if (isShooterUpgrade && selected.Count > 0)
                    {
                        list.Add(selected[0]);
                    }
                    else
                    {
                        list.Add(abi);
                    }
                }

            }
        }
        return list;
    }
    public int RandomIDAbi()
    {
        List<int> listAtkOwnNotFull = GetListAtkOwnedNotMax();
        List<int> listAtkNotFull = GetListAtkNotMax();
        List<int> listPassOwnNotFull = GetListPassiveOwnedNotMax();
        List<int> listPassNotFull = GetListPassiveNotMax();



        int numberAtkAbiOwned = GetOwnedAbiAtkCount();
        int numberPassiveAbiOwned = passiveAbiOwned.Count;
        float numberLimitRandomAtkAbi = 1f;

        numberLimitRandomAtkAbi = valueConfigRandomAbility.GetValueConfig(numberAtkAbiOwned);

        double max = 1f;
        double min = 0f;
        double randomNumber = rand.NextDouble() * (max - min) + min;
        List<int> pool = new();
        if (randomNumber < numberLimitRandomAtkAbi)
        {
            //random ra attack
            if (numberAtkAbiOwned < 4)
            {
                pool = listAtkNotFull.ToList();
            }
            else
            {
                pool = listAtkOwnNotFull.ToList();
                if (pool.Count == 0)
                {
                    if (numberPassiveAbiOwned < 4)
                    {
                        pool = listPassNotFull.ToList();
                    }
                    else
                    {
                        pool = listPassOwnNotFull.ToList();
                    }
                }
            }
        }
        else
        {
            //random ra passive
            if (numberPassiveAbiOwned < 4)
            {
                pool = listPassNotFull.ToList();
            }
            else
            {
                pool = listPassOwnNotFull.ToList();
                if (pool.Count == 0)
                {
                    if (shooterAbiOwned.Count < 4)
                    {
                        pool = listAtkNotFull.ToList();
                    }
                    else
                    {
                        pool = listAtkOwnNotFull.ToList();
                    }
                }
            }
        }

        if (pool.Count == 0)
        {
            //co 2 truong hop,1 la thuc su het ,2 la chuyen sang 2 cai special
            int countIDCaChe = idsCache.Count;
            if (countIDCaChe == 0)//khong con gi de pool ,cung khong co bo nho dem => het thuc su roi ,lay phan tu dau tien cua special va them -1 vao cache de kiem tra
            {
                idsCache.Add(-1);
                return idSpecial[0];
            }
            else if (countIDCaChe == 1)//neu bo nho dem co 1 phan tu va chinh la -1 => phan tu truoc do la special => tiep tuc lay ra cai special con lai,tiep tuc add -1 vao de danh dau
            {
                idsCache.Add(-1);
                return idSpecial[1];
            }
            else
            {
                idsCache.Add(-1);
                return idSpecial[1];
            }
        }
        else
        {
            int r = UnityEngine.Random.Range(0, pool.Count);
            idsCache.Add(pool[r]);
            return pool[r];

        }
    }
    public AbilityItem RandomAbilityVer3()
    {
        int idRandom = RandomIDAbi();
        AbilityItem abi = listAbilities.FirstOrDefault(x => x.id == idRandom);
        return abi;
    }


    public bool CanShowAbility(AbilityItem abi)
    {

        int levelAbi = GetLevelAbility(abi);

        if (levelAbi < 5) return true;
        else if (levelAbi > 5) return false;

        bool isSupremeAbi = IsAbiSupreme(abi);
        return isSupremeAbi;//cho xuat hien lan cuoi
    }
    public bool IsAbiSupreme(AbilityItem abi)
    {
        int levelAbi = GetLevelAbility(abi);
        if (levelAbi < 5 || levelAbi > 5) return false;
        if (abi.abilityTag != AbilityTags.Shooter) return false;

        //5 sao va co passive bo tro
        for (int i = 0; i < passiveAbiOwned.Count; i++)
        {
            for (int j = 0; j < passiveAbiOwned[i].passiveMatchingWithAttackIds.Length; j++)
            {
                if (abi.id == passiveAbiOwned[i].passiveMatchingWithAttackIds[j])
                {
                    return true;
                }
            }
        }

        return false;
    }
    public bool IsAtkInListAtk(AbilityItem abi)
    {
        for (int i = 0; i < shooterAbiOwned.Count; i++)
        {
            if (abi.id == shooterAbiOwned[i].id) return true;
        }
        return false;
    }
    public bool isPassiveInListPassive(AbilityItem abi)
    {
        for (int i = 0; i < passiveAbiOwned.Count; i++)
        {
            if (abi.id == passiveAbiOwned[i].id) return true;
        }
        return false;
    }
    public int GetIndexInListAtk(AbilityItem abi)
    {
        for (int i = 0; i < shooterAbiOwned.Count; i++)
        {
            if (abi.id == shooterAbiOwned[i].id) return i;
        }
        return shooterAbiOwned.Count;//chua tung xuat hien
    }
    public int GetIndexInListPassive(AbilityItem abi)
    {
        for (int i = 0; i < passiveAbiOwned.Count; i++)
        {
            if (abi.id == passiveAbiOwned[i].id) return i;
        }
        return passiveAbiOwned.Count;//chua tung xuat hien
    }

    public int GetLevelAbility(AbilityItem ability)
    {
        if (ability.abilityTag == AbilityTags.Special) return 0;
        var abilitySelect = selectedAbilities.FirstOrDefault(x => x.id == ability.id);

        if (abilitySelect == null) return 0;
        if (abilitySelect.abilityTag == AbilityTags.Shooter)
        {
            return abilitySelect.GetUpgradeLevel() + 1;
        }
        else
        {
            return selectedAbilities.Count(x => x.id == abilitySelect.id);
        }
    }
    public Sprite GetSpriteAtkOwnedById(int id)
    {
        for (int i = 0; i < shooterAbilities.Count; i++)
        {
            if (id == shooterAbilities[i].id)
            {
                return shooterAbilities[i].imageSprite;
            }
        }
        return null;
    }

    private void UpdateAtkAbiOwned()
    {
        shooterAbiOwned = selectedAbilities.Where(x => x.abilityTag == AbilityTags.Shooter)
               .GroupBy(x => x.id).Select(group => group.First()).ToList();
    }

    private void UpdatePassiveAbiOwned()
    {
        passiveAbiOwned = selectedAbilities.Where(x => x.abilityTag == AbilityTags.Passive)
                .GroupBy(x => x.id).Select(group => group.First()).ToList();
    }


    public List<AbilityItem> GetAbilitiesFromPool2()
    {
        if (threeAbilities.Count < 3)
        {
            var ability = RandomAbilityVer3();
            if (ability.abilityTag == AbilityTags.Special)
            {
                threeAbilities.Add(ability);
                return GetAbilitiesFromPool2();
            }
            else
            {
                var found = threeAbilities.Find(a => a.id == ability.id);

                bool isShooterUpgrade = false;
                if (ability.abilityTag == AbilityTags.Shooter)
                {
                    var abilityCheckSelect = GetSelectedAbilities().FirstOrDefault(x => x.id == ability.id);
                    var abilityConfig = abilityShooterConfig.GetAbilityShooterByID(ability.id);
                    isShooterUpgrade = abilityCheckSelect == null || abilityCheckSelect.GetUpgradeLevel() <
                        abilityConfig.abilityShooterController.abilityUpgradeConfigs.Count;
                }
                else if (ability.abilityTag == AbilityTags.Passive)
                {
                    //chienhm
                    //khong phai attack
                    var abilityCheckSelect = GetSelectedAbilities().FirstOrDefault(x => x.id == ability.id);
                    if (abilityCheckSelect != null)
                    {
                        abilityCheckSelect.GetUpgradeLevel();
                    }
                }



                var selected = selectedAbilities.FindAll(a => a.id == ability.id);

                var checkCache = cacheAbilities.FindIndex(i => i == ability.id);

                if (found == null && !string.IsNullOrEmpty(ability.name.ToString()) && checkCache <= -1)
                {
                    if (selected.Count == 0 ||
                        (isShooterUpgrade && checkCache == -1) ||
                        (ability.abilityTag == AbilityTags.Passive && selected.Count > 0 && ability.limit > 0 && selected.Count < ability.limit))
                    {
                        if (isShooterUpgrade && selected.Count > 0)
                        {
                            threeAbilities.Add(selected[0]);
                        }
                        else
                        {
                            threeAbilities.Add(ability);
                        }

                        //cacheAbilities.Add(ability.id);
                    }
                }

                return GetAbilitiesFromPool2();
            }
        }
        else
        {
            idsCache.Clear();
            MMEventManager.TriggerEvent(new ShowAbilityOptionsEvent() { selectedAbilities = threeAbilities });
            return threeAbilities;
        }
    }

    public List<AbilityItem> GetAbilitiesMotherShip()
    {
        List<AbilityItem> abilities = new();

        AbilityItem abi1 = motherShipAbi[0];
        abilities.Add(abi1);

        if (motherShipAbiRepeat.Count != 0)
        {
            AbilityItem abi2 = motherShipAbiRepeat[0];
            abilities.Add(abi2);
        }
        else
        {
            abilities.Add(abi1);
        }


        return abilities;
    }

    public bool IsAbilityUpgrade(int abilityId)
    {
        var ability = GetSelectedAbilities().FirstOrDefault(x => x.id == abilityId);
        var abilityConfig = abilityShooterConfig.GetAbilityShooterByID(abilityId);

        return abilityConfig != null &&
               (ability == null || ability.GetUpgradeLevel() <
                   abilityConfig.abilityShooterController.abilityUpgradeConfigs.Count);
    }

    private bool CheckRequiredIds(AbilityItem ability)
    {
        var requiredIds = ability.requiredId;
        if (requiredIds.Length <= 0) return true;
        bool found = false;

        for (var i = 0; i < requiredIds.Length; i++)
        {
            var selected = selectedAbilities.Find(a => a.id == requiredIds[i]);
            if (selected != null)
            {
                found = true;
                break;
            }
        }

        return found;
    }

    public void ClearAbilitiesList()
    {
        threeAbilities.Clear();
        cacheAbilities.Clear();

        idsCache.Clear();

    }
    
    public void UpdateSelectedAbilities(AbilityItem ability)
    {
        Debug.Log("UpdateSelectedAbilities");
        bool recordUprade = true;//record upgrade for restore after resume
        if (ability.abilityEffect != null)
        {
            ability.abilityEffect.ActiveEffect(this);
            recordUprade = ability.abilityEffect.IsRecordAbilitySelect();
        }
        var abilitySelect = selectedAbilities.FirstOrDefault(x => x.id == ability.id);
        MMEventManager.TriggerEvent(new SelectedAbilitiesEvent()
        {
            abilityId = ability.id,
            abiData = ability
        });

        if (abilitySelect != null && IsAbilityUpgrade(ability.id))
        {
            //auto upgrade by level, for single choice
            UpgradeAbility(abilitySelect, string.Empty);
            return;
        }

        if (recordUprade)
        {
            selectedAbilities.Add((AbilityItem)SerializationUtility.CreateCopy(ability));
        }
        UpdateAtkAbiOwned();
        UpdatePassiveAbiOwned();
        if (recordUprade)
        {
            ability = selectedAbilities[^1];
        }

        if (ability.atkPartern != PlaneAttackPartern.undefined)
        {
            PlaneController.Instance.UpdateAtkPartern(ability.atkPartern);
            UpdateVFXBulletHit(ability.atkPartern);
        }

        var charStatComp = PlaneController.Instance.GetCharacterStatComponent();
        if (ability.statModifiers.Count > 0)
        {
            charStatComp.AddBuff(ability.statModifiers);
        }

        // check ability tag and move update piority
        var tag = ability.tag;
        var abilityCategory = ability.abilityTag;



        switch (abilityCategory)
        {
            case AbilityTags.PowerUp:
                powerUpCategory.ApplyAbility(ability);
                break;
            case AbilityTags.Blast:
                ApplyBlastEffect(ability);
                break;
            case AbilityTags.Missile:
                StartCoroutine(ApplyMissileEffect(ability));
                break;
            case AbilityTags.Circle:
                ApplyOrbitEffect(ability);
                break;
            case AbilityTags.Laser:
                ApplyLaserEffect(ability);
                break;
            case AbilityTags.Shooter:
                ApplyShooterEffect(ability);
                int count = 0;
                ability.acquired = true;
                foreach (var upgradeId in ability.GetUpgradeLog())
                {
                    ApplyShooterEffect(ability, count, upgradeId);
                    count++;
                }

                break;
        }

        if (string.IsNullOrEmpty(tag)) return;
        var piority = ability.piority;
        var abilities = listAbilities.FindAll(a => a.tag == tag);
        for (var i = 0; i < abilities.Count; i++)
        {
            //abilities[i].piority += 1;
        }

        switch (piority)
        {
            case AbilityPiority.Low:
                poolLow = listAbilities.FindAll(a => a.piority == AbilityPiority.Low);
                poolMedium = listAbilities.FindAll(a => a.piority == AbilityPiority.Medium);
                break;
            case AbilityPiority.Medium:
                poolMedium = listAbilities.FindAll(a => a.piority == AbilityPiority.Medium);
                poolHigh = listAbilities.FindAll(a => a.piority == AbilityPiority.High);
                break;
            case AbilityPiority.High:
                poolHigh = listAbilities.FindAll(a => a.piority == AbilityPiority.High);
                poolHighest = listAbilities.FindAll(a => a.piority == AbilityPiority.Highest);
                break;
            case AbilityPiority.Highest:
                poolHigh = listAbilities.FindAll(a => a.piority == AbilityPiority.High);
                poolHighest = listAbilities.FindAll(a => a.piority == AbilityPiority.Highest);
                break;
        }
    }

    public void UpgradeAbility(AbilityItem ability, string upgradeId)
    {
        int level = ability.GetUpgradeLevel();
        ApplyShooterEffect(ability, level, upgradeId);
    }

    public AbilityShooterConfig abilityShooterConfig;

    private void ApplyShooterEffect(AbilityItem ability, int level = -1, string upgradeId = "")
    {
        var applyAbility = abilityShooterConfig.GetAbilityShooterByID(ability.id);
        if (applyAbility != null)
        {
            // var upgrade = applyAbility.abilityShooterController.GetUpgradeLevel(level, upgradeId);
            var upgrade = applyAbility.abilityShooterController.FindUpgrade(upgradeId);
            if (!string.IsNullOrWhiteSpace(upgradeId) && upgrade != null)
            {
                var abilitySelect = selectedAbilities.FirstOrDefault(x => x.id == ability.id);
                if (abilitySelect != null)
                {
                    abilitySelect.RecordUpgrade(upgrade.id);
                    MMEventManager.TriggerEvent(new SelectAbilityEvoEvent()
                    {
                        abilityId = abilitySelect.id,
                        upgradeId = upgradeId,
                        level = abilitySelect.GetUpgradeLevel(),
                        maxLevel = applyAbility.abilityShooterController.GetMaxUpgradeLevel(),
                        abiData = abilitySelect
                    });
                }
            }

            PlaneController.Instance.ApplyAbility(applyAbility, upgrade);
        }
    }

    public List<AbilityItem> AvailableAbilities()
    {
        return threeAbilities;
    }

    public void UpdateLevel()
    {
        UpgradeLevel++;
    }

    public void ReRoll()
    {
        threeAbilities.Clear();
    }

    public List<AbilityItem> GetSelectedAbilities()
    {
        return selectedAbilities;
    }


    public int GetNumberAtkAbiOwned()
    {
        return shooterAbiOwned.Count;
    }

    public int GetNumberPassiveAbiOwned()
    {
        return passiveAbiOwned.Count;
    }

    public void ApplyBlastEffect(AbilityItem ability)
    {
        var weapon = weaponEffectManager.SpawnWeapon(WeaponType.Blast, ability);

        switch (ability.id)
        {
            case 15:
                weaponEffectManager.ApplyWeaponEffect<BlastWeapon>(WeaponEffect.Radiant, weapon);
                break;
            case 16:
                weaponEffectManager.ApplyWeaponEffect<BlastWeapon>(WeaponEffect.Frozen, weapon);
                break;
            case 17:
                weaponEffectManager.ApplyWeaponEffect<BlastWeapon>(WeaponEffect.Corrosive, weapon);
                break;
            case 18:
                weaponEffectManager.ApplyWeaponEffect<BlastWeapon>(WeaponEffect.Shock, weapon);
                break;
        }
    }

    public IEnumerator ApplyMissileEffect(AbilityItem ability)
    {

        switch (ability.id)
        {
            case 59:
                yield return new WaitForSeconds(1f);
                var weapon1 = weaponEffectManager.SpawnWeapon(WeaponType.Missile, ability);
                weaponEffectManager.ApplyWeaponEffect<MissileWeapon>(WeaponEffect.Corrosive, weapon1);
                break;
            case 60:
                yield return new WaitForSeconds(2f);
                var weapon2 = weaponEffectManager.SpawnWeapon(WeaponType.Missile, ability);
                weaponEffectManager.ApplyWeaponEffect<MissileWeapon>(WeaponEffect.Frozen, weapon2);
                break;
            case 61:
                yield return new WaitForSeconds(3f);
                var weapon3 = weaponEffectManager.SpawnWeapon(WeaponType.Missile, ability);
                weaponEffectManager.ApplyWeaponEffect<MissileWeapon>(WeaponEffect.Radiant, weapon3);
                break;
            case 62:
                yield return new WaitForSeconds(4f);
                var weapon4 = weaponEffectManager.SpawnWeapon(WeaponType.Missile, ability);
                weaponEffectManager.ApplyWeaponEffect<MissileWeapon>(WeaponEffect.Shock, weapon4);
                break;
        }
    }

    public void ApplyOrbitEffect(AbilityItem ability)
    {
        var weapon = weaponEffectManager.SpawnWeapon(WeaponType.Circle, ability);
        switch (ability.id)
        {
            case 29:
                weaponEffectManager.ApplyWeaponEffect<OrbitWeapon>(WeaponEffect.Corrosive, weapon);
                break;
            case 30:
                weaponEffectManager.ApplyWeaponEffect<OrbitWeapon>(WeaponEffect.Frozen, weapon);
                break;
            case 31:
                weaponEffectManager.ApplyWeaponEffect<OrbitWeapon>(WeaponEffect.Radiant, weapon);
                break;
            case 32:
                weaponEffectManager.ApplyWeaponEffect<OrbitWeapon>(WeaponEffect.Shock, weapon);
                break;
        }
    }

    public void ApplyLaserEffect(AbilityItem ability)
    {
        var weapon = weaponEffectManager.SpawnWeapon(WeaponType.Laser, ability);
        switch (ability.id)
        {
            case 25:
                weaponEffectManager.ApplyWeaponEffect<LaserWeapon>(WeaponEffect.Corrosive, weapon);
                break;
            case 26:
                weaponEffectManager.ApplyWeaponEffect<LaserWeapon>(WeaponEffect.Frozen, weapon);
                break;
            case 27:
                weaponEffectManager.ApplyWeaponEffect<LaserWeapon>(WeaponEffect.Radiant, weapon);
                break;
            case 28:
                weaponEffectManager.ApplyWeaponEffect<LaserWeapon>(WeaponEffect.Shock, weapon);
                break;
        }
    }

    public float GetBaseDamage()
    {
        // baseDamage += baseDamage * dmgMultiple;
        return baseDamage * dmgMultiple;
    }

    public float GetAttackSpeed()
    {
        return atkSpeedMultiple;
    }

    public void SetAtkSpeedMultiple()
    {
        atkSpeedMultiple = atkSpeedMultiple + 0.25f;
    }

    public void SetCritical()
    {
        baseCritRate += 0.1f;
        baseCritDamageMultiple += 0.3f;
    }

    public void SetDamage()
    {
        dmgMultiple = dmgMultiple + 0.3f;
        PlaneController.Instance.ApplyNewDamage(GetBaseDamage());
    }

    private IEnumerator ApplySettings()
    {
        yield return new WaitUntil(() => GameServiceManager.Instance.planeSettings != null);
        var settings = GameServiceManager.Instance.planeSettings;
        baseDamage = settings.baseDamage;
        baseCritRate = settings.baseCritRate;
        baseCritDamageMultiple = settings.baseCritDamageMultiple;
    }

    private void Load()
    {
        var data = new SaveLevelData();
        if (GameServiceManager.Instance.isResumeGame && playerDataVariable.Value.IsHasLastSaved())
        {
            data = playerDataVariable.LoadBattleData();
        }

        saveData = data;
        MMEventManager.TriggerEvent(new StartPlayEvent()
        {
            isResume = GameServiceManager.Instance.isResumeGame,
            playData = saveData
        });
        // saveData = dataManagerJson.Load(data);
    }

    public void SaveFirstTime()
    {
        inventory.RemoveItem(energyItem, energySO.energyPerPlay);
        Save();
    }    
    IEnumerator LoadData()
    {
        if (!GameServiceManager.Instance.isResumeGame)
        {
            Manager.Instance.saveData.mapId = MapManager.Instance.GetCurrentMapId();
            //inventory.RemoveItem(energyItem, energySO.energyPerPlay);
            //Save();
            yield break;
        }
        yield return new WaitUntil(() => { return saveData != null; });
        MapManager.Instance.SetDefaultMap(saveData.mapId);
        if (saveData.level > 0) UpgradeLevel = (int)saveData.level;
    }

    private IEnumerator LoadTalent()
    {
        yield return new WaitUntil(() => PlaneController.Instance != null);
        foreach (var slot in playerDataVariable.Value.inventory.GetItems<TalentItem>())
        {
            var item = slot.GetItem();
            foreach (var useItem in item.useItemControllers)
            {
                var useCtrl = useItem.Clone();
                useCtrl.Init(useItem.GetFindOwner()?.GetOwner(), slot.GetItem(), slot);
            }
        }
    }

    private void Save()
    {
        saveData.listAbilities = selectedAbilities;
        saveData.level = UpgradeLevel;
        // dataManagerJson.Save(saveData);
        playerDataVariable.SaveBattleData(saveData);
        //dataManager.Save(saveData);
    }

    public void ApplyAbilities()
    {
        Debug.Log($"saveData.listAbilities.Count " + saveData.listAbilities.Count);
        for (var i = 0; i < saveData.listAbilities.Count; i++)
        {
            UpdateSelectedAbilities(saveData.listAbilities[i]);
        }
    }

    public void UpdateVFXBulletHit(PlaneAttackPartern atkPartern)
    {
        switch (atkPartern)
        {
            case PlaneAttackPartern.Spread:
                Debug.Log("Doi vfx Spread");
                curentImpackEnemyVfx = spreadImpackEnemyVfx;
                break;
            case PlaneAttackPartern.Twist:
                Debug.Log("Doi Vfx Twist");
                curentImpackEnemyVfx = twistImpackEnemyVfx;
                break;
            case PlaneAttackPartern.Crossing:
                Debug.Log("Doi Vfx Crossing");
                curentImpackEnemyVfx = crossingImpackEnemyVfx;
                break;

        }
    }

    public void OnMMEvent(SelectCardEventData eventType)
    {
        Save();
    }

    public CardSelectEvo cardPanelEvo;

    public void OnMMEvent(SelectCardNeedEvo eventType)
    {
        cardPanelEvo.SetData(eventType);
        cardPanelEvo.Show();
    }
    bool isPowered = false;

    public void PowerUpAtkPartern(int abilityId)
    {
        var selectedAbility = selectedAbilities.FirstOrDefault(x => x.id == abilityId);
        if (abilityId == 1 && selectedAbility != null)
        {
            selectedAbility = listAbilities.FirstOrDefault(x => x.id == 11);

        }
        if (selectedAbility != null && selectedAbility.abilityTag != AbilityTags.Shooter && selectedAbility.limit == 1)
        {
            Debug.Log("Ability Limit 1");
            return;
        }
        if (selectedAbility == null)
        {

            selectedAbility = listAtkParterns.FirstOrDefault(x => x.id == abilityId);
        }
        if (selectedAbility == null)
        {
            selectedAbility = listAbilities.FirstOrDefault(x => x.id == abilityId);
        }

        if (selectedAbility != null)
        {
            // powerUpCategory.ApplyAbility(selectedAbility);

            UpdateSelectedAbilities(selectedAbility);
        }
    }
    public Sprite GetSpriteFinalAbility(AbilityItem abi)
    {
        int id = abi.id;
        AbilityShooterItem abilityShooterInitConfig = abilityShooterConfig.GetAbilityShooterByID(id);
        AbilityShooterController shooterController = abilityShooterInitConfig.abilityShooterController;
        AbilityUpgradeConfig abilityUpgradeConfig = shooterController.abilityUpgradeConfigs[^1];
        AbilityUpgrade abilityUpgrade = abilityUpgradeConfig.abilityUpgradeOptions[^1];
        return abilityUpgrade.imageSprite;
    }
}

[System.Serializable]
public class FindOwnerInventoryPlane : IFindEffectOwner
{
    public IOwnerEffect GetOwner()
    {
        return PlaneController.Instance;
    }
}

[System.Serializable]
public class ShowAbilityOptionsEvent
{
    public List<AbilityItem> selectedAbilities;
}

[System.Serializable]
public class StartPlayEvent
{
    public bool isResume;
    public SaveLevelData playData;
}

[System.Serializable]
public class GameManagerDisabledEvent
{

}

[System.Serializable]
public class SelectedAbilitiesEvent
{
    public int abilityId;
    public AbilityItem abiData;
}

[System.Serializable]
public class SelectAbilityEvoEvent
{
    public int abilityId;
    public string upgradeId;
    public int level;
    public int maxLevel;
    public AbilityItem abiData;
    public bool IsSupreme => level == maxLevel;
    public bool IsEvoOption => level == 2 || level == 4;
}

[System.Serializable]
public class StartWave
{
    public int stage;
    public int wave;
}

[System.Serializable]
public class ResultLoseEvent
{
    public int stage;
    public int wave;
}
[System.Serializable]
public class ResultWinEvent
{
    public int stage;
    public int wave;
}

[System.Serializable]
public class WaveClearEvent
{
    public int stage;
    public int wave;
    public float time;
}