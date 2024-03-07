using System.Collections.Generic;
using UnityEngine;
using System;
using System.Collections;
using System.Linq;
using Game02ToolEditor;
using com.ootii.Messages;
using ScriptableObjectArchitecture;
using MoreMountains.Tools;
using Sirenix.Serialization;
using SpaceShip.Core;
using SpaceShip.SO_Data;
using SpaceShip.UI;
using UnityEngine.Serialization;

public class Manager : MonoBehaviour, MMEventListener<SelectCardEventData>, MMEventListener<SelectCardNeedEvo>
{
    public GamePlayConfig gamePlayConfig;
    public static bool isShowVideo;

    public const string url = "https://play.google.com/store/apps/details?id=";

    public int UpgradeLevel = 1;

    public bool isEndGame;

    [Header("Ability Categories")] [SerializeField] 
    private CategoryPowerUp powerUpCategory;

    [SerializeField] private WeaponEffectManager weaponEffectManager;

    [HideInInspector] public float baseDamage { get; private set; }

    [HideInInspector] public float dmgMultiple { get; private set; }

    [HideInInspector] public float baseCritRate { get; private set; }

    [HideInInspector] public float baseCritDamageMultiple { get; private set; }

    [HideInInspector] public float atkSpeedMultiple { get; private set; }

    [HideInInspector] public float recoverRate = 0f;

    private List<AbilityItem> listAbilities;

    private List<AbilityItem> threeAbilities = new();

    private List<AbilityItem> poolLow = new();

    private List<AbilityItem> poolMedium = new();

    private List<AbilityItem> poolHigh = new(); 

    private List<AbilityItem> poolHighest = new();

    private List<AbilityItem> selectedAbilities = new();

    private List<AbilityItem> shooterAbilities = new();

    private List<AbilityItem> specialAtilities = new();

    private List<AbilityItem> passiveAbilities = new();

    private List<AbilityItem> shooterAbiOwned = new();
    public List<AbilityItem> ShooterAbiOwned => shooterAbiOwned;
     
    private List<AbilityItem> passiveAbiOwned = new();

    public List<AbilityItem> PassiveAbiOwned => passiveAbiOwned;

    private System.Random rand = new();

    private System.Random randomInPool = new();

    private List<AbilityItem> listAtkParterns = new();

    private List<int> cacheAbilities = new();

    private int roll;

    private string file = "planedata.txt";

    public IDataManager dataManagerJson;

    public SaveLevelData saveData = new();

    public PlayerDataVariable playerDataVariable;

    [SerializeField] private ValueConfigRandomAbility valueConfigRandomAbility;  
    [SerializeField] private GameObject spreadImpackEnemyVfx;
    [SerializeField] private GameObject twistImpackEnemyVfx;
    [SerializeField] private GameObject crossingImpackEnemyVfx;
    public GameObject curentImpackEnemyVfx; //default
	public CommonConfigSO commonConfigSO;


    public static Manager Instance { get; private set; }
    public int currentEnemyDie { get; internal set; }

    private List<int> idsCache = new();//10 15 20
    private List<int> idSpecial = new List<int> { 41,42 };

    private void Awake()
    {
        Instance = this;
        dataManagerJson = new JsonDB(file);
    }

    private void Start()
    {
        Load();
        StartCoroutine("LoadData");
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
            shooterAbilities = listAbilities.FindAll(a =>a.abilityTag == AbilityTags.Shooter);
            passiveAbilities = listAbilities.FindAll(a => a.abilityTag ==AbilityTags.Passive);
            specialAtilities = listAbilities.FindAll(a=>a.abilityTag == AbilityTags.Special);//2 abiliti tang vang va tang mau

        }

        baseDamage = 1f;
        if (!GameServiceManager.Instance.isResumeGame)
            Manager.Instance.saveData.mapId = MapManager.Instance.GetCurrentMapId();

       

        UpdateAtkAbiOwned();
        UpdatePassiveAbiOwned();
    }

    private void OnEnable()
    {
        MMEventManager.AddListener<SelectCardEventData>(this);
        MMEventManager.AddListener<SelectCardNeedEvo>(this);
    }

    private void OnDisable()
    {
        MMEventManager.RemoveListener<SelectCardEventData>(this);
        MMEventManager.RemoveListener<SelectCardNeedEvo>(this);
    }

    private void OnDestroy()
    {
        // Save();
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
        return list;
    }    
    public List<int> GetListPassiveNotMax()//List ID passive chua full va khong co trong idsCache
    {
        List<int> list = new List<int>();
        for(int i=0;i < passiveAbilities.Count;i++)
        {
            //neu khong full va khong co trong idsCache
            if (CanShowAbility(passiveAbilities[i]) && !idsCache.Contains(passiveAbilities[i].id))
            {
                list.Add(passiveAbilities[i].id);
            }    
        }    
        return list;

    }
    public List<int>GetListAtkOwnedNotMax()//List ID atk da so huu nhung chua full va khong co trong idsCache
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
        return list;
    }    
    public List<int>GetListPassiveOwnedNotMax()//List ID passive da so huu nhung chua full va khong co trong idsCache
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
        List<int> pool;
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
                if (idsCache[0] == -1)
                {
                    return idSpecial[1];
                }
                else
                {
                    return idSpecial[0];
                }
            }
            else
            {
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
    //public AbilityItem RandomAbilityVer2()
    //{
    //    int numberAtkAbiOwned = GetOwnedAbiAtkCount();
    //    float numberLimitRandomAtkAbi = 1f;
      
    //    if(valueConfigRandomAbility ==null)
    //    {
    //        Debug.LogError("Value Config Random Ability null");
    //    }
    //    numberLimitRandomAtkAbi = valueConfigRandomAbility.GetValueConfig(numberAtkAbiOwned);
    //    //numberLimitRandomAtkAbi = 1;

    //    double max = 1f;
    //    double min = 0f;
    //    double randomNumber = rand.NextDouble() * (max - min) + min;
    //    List<AbilityItem> pool = new List<AbilityItem>();

    //    if(randomNumber < numberLimitRandomAtkAbi)
    //    {
    //        //AttackAbility
            
    //        if (shooterAbiOwned.Count < 4)
    //        {
    //            pool = shooterAbilities;
    //        }
    //        else
    //        {
    //            pool = shooterAbiOwned;
    //        }    
    //    }  
    //    else
    //    {
    //        //PassiveAbility
            
    //        if (passiveAbiOwned.Count < 4)
    //        {
    //            pool = passiveAbilities;
    //        }
    //        else
    //        {
    //            pool = passiveAbiOwned;
    //        }    
    //    }
    //    randomInPool = new();
    //    var randomItem = randomInPool.Next(0, pool.Count);
    //    // Check required
    //    var ability = pool[randomItem];

    //    var checkRequiredIds = CheckRequiredIds(ability);
    //    bool checkCanShow = CanShowAbility(ability);
    //    if (!checkRequiredIds || !checkCanShow) return RandomAbilityVer2();

    //    return pool[randomItem];
    //}    
   
    private bool CanShowAbility(AbilityItem abi)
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
        if(abi.abilityTag != AbilityTags.Shooter)return false;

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
        for(int i =0;i< shooterAbiOwned.Count;i++)
        {
            if (abi.id == shooterAbiOwned[i].id) return i;
        }
        return shooterAbiOwned.Count;//chua tung xuat hien
    }    
    public int GetIndexInListPassive(AbilityItem abi)
    {
        for(int i=0;i<passiveAbiOwned.Count;i++)
        {
            if (abi.id == passiveAbiOwned[i].id) return i;
        }    
        return passiveAbiOwned.Count;//chua tung xuat hien
    }    
    public int GetLevelAbility(AbilityItem ability)
    {
        if (ability.abilityTag == AbilityTags.Special) return 0;
        var abilitySelect = selectedAbilities.FirstOrDefault(x => x.id == ability.id);

        if(abilitySelect == null) return 0;
        if(abilitySelect.abilityTag == AbilityTags.Shooter)
        {
            return abilitySelect.GetUpgradeLevel() + 1;
        }
        else
        {
            return selectedAbilities.Count(x=>x.id == abilitySelect.id);    
        }    
    }
    public Sprite GetSpriteAtkOwnedById(int id)
    {
        for(int i=0;i < shooterAbilities.Count;i++)
        {
            if(id == shooterAbilities[i].id)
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
        passiveAbiOwned = selectedAbilities.Where(x => x.abilityTag == AbilityTags.Passive )
                .GroupBy(x => x.id).Select(group => group.First()).ToList();
    }

    //public AbilityItem RandomAbility()
    //{
    //    double low = 0.4f;
    //    double medium = 0.3f;
    //    double high = 0.2f;
    //    double highest = 0.1f;
    //    double min = 0;
    //    double max = 1f;

    //    List<AbilityItem> pool = new List<AbilityItem>();
    //    for (int i = 0; i < 1000; i++)
    //    {
    //        double randomNumber = rand.NextDouble() * (max - min) + min;
    //        if (randomNumber <= low)
    //        {
    //            //Debug.Log("Low Pool");
    //            pool = poolLow;
    //            break;
    //        }

    //        else if (randomNumber <= low + medium)
    //        {
    //            //Debug.Log("Medium Pool");
    //            pool = poolMedium;
    //            break;
    //        }

    //        else if (randomNumber <= low + medium + high)
    //        {
    //            //Debug.Log("High Pool");
    //            pool = poolHigh;
    //            break;
    //        }
    //        else
    //        {
    //            //Debug.Log("Highest Pool");
    //            pool = poolHighest;
    //            break;
    //        }
    //    }

    //    if (pool.Count <= 0) return RandomAbility();
    //    if (UpgradeLevel == 2) pool = listAtkParterns; // Get list atk parterns to random at level 2
    //    randomInPool = new();
    //    var randomItem = randomInPool.Next(0, pool.Count);
    //    // Check required
    //    var ability = pool[randomItem];

    //    var checkRequiredIds = CheckRequiredIds(ability);
    //    if (!checkRequiredIds) return RandomAbility();

    //    return pool[randomItem];
    //}
    public List<AbilityItem> GetAbilitiesFromPool2()
    {
        if(threeAbilities.Count  < 3 )
        {
            var ability = RandomAbilityVer3();
            if(ability.abilityTag == AbilityTags.Special)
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

                        cacheAbilities.Add(ability.id);
                    }
                }

                return GetAbilitiesFromPool2();
            }
        }
        else
        {
            return threeAbilities;
        }
    }
    //public List<AbilityItem> GetAbilitiesFromPool()
    //{
        
    //    if (threeAbilities.Count < 3)
    //    {
    //        if (cacheAbilities.Count > listAbilities.Count - 3 || cacheAbilities.Count > listAtkParterns.Count - 3 ||
    //            cacheAbilities.Count > 9) cacheAbilities.Clear();
    //        //var ability = RandomAbility();

    //        //var ability = RandomAbilityVer2();//ChienhmTest
    //        var ability = RandomAbilityVer3();//ChienhmTest

            
    //        var found = threeAbilities.Find(a => a.id == ability.id);
           
    //        bool isShooterUpgrade = false;
    //        if (ability.abilityTag == AbilityTags.Shooter)
    //        {
    //            var abilityCheckSelect = GetSelectedAbilities().FirstOrDefault(x => x.id == ability.id);
    //            var abilityConfig = abilityShooterConfig.GetAbilityShooterByID(ability.id);
    //            isShooterUpgrade = abilityCheckSelect == null || abilityCheckSelect.GetUpgradeLevel() <
    //                abilityConfig.abilityShooterController.abilityUpgradeConfigs.Count;
    //        }
    //        else if(ability.abilityTag == AbilityTags.Passive)
    //        {
    //            //chienhm
    //            //khong phai attack
    //            var abilityCheckSelect = GetSelectedAbilities().FirstOrDefault(x => x.id == ability.id);
    //            if(abilityCheckSelect != null)
    //            {
    //                abilityCheckSelect.GetUpgradeLevel();
    //            }    
    //        }
           


    //        var selected = selectedAbilities.FindAll(a => a.id == ability.id);

    //        var checkCache = cacheAbilities.FindIndex(i => i == ability.id);

    //        if (found == null && !string.IsNullOrEmpty(ability.name.ToString()) && checkCache <= -1)
    //        {
    //            if (selected.Count == 0 ||
    //                (isShooterUpgrade && checkCache==-1) ||
    //                (ability.abilityTag == AbilityTags.Passive && selected.Count > 0 && ability.limit > 0 && selected.Count < ability.limit))
    //            {
    //                if (isShooterUpgrade && selected.Count > 0)
    //                {
    //                    threeAbilities.Add(selected[0]);
    //                }
    //                else
    //                {
    //                    threeAbilities.Add(ability);
    //                }

    //                cacheAbilities.Add(ability.id);
    //            }
    //        }

    //        //if (roll > 1000) return threeAbilities;
    //        //roll++;
    //        return GetAbilitiesFromPool();
    //    }
    //    else
    //    {
    //        return threeAbilities;
    //    }
    //}

    private bool IsAbilityUpgrade(int abilityId)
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

        var abilitySelect = selectedAbilities.FirstOrDefault(x => x.id == ability.id);
       
        if (abilitySelect != null && IsAbilityUpgrade(ability.id))
        {
            UpgradeAbility(abilitySelect);
            return;
        }

        selectedAbilities.Add((AbilityItem)SerializationUtility.CreateCopy(ability));
        UpdateAtkAbiOwned();
        UpdatePassiveAbiOwned();

        ability = selectedAbilities[^1];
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

    public void UpgradeAbility(AbilityItem ability, string upgradeId = "")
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
            if (upgrade != null)
            {
                var abilitySelect = selectedAbilities.FirstOrDefault(x => x.id == ability.id);
                abilitySelect?.RecordUpgrade(upgrade.id);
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

    public List<AbilityItem> GetAtkAbiOwned()
    {
        return shooterAbiOwned;
    }

    public List<AbilityItem> GetPassiveAbiOwned()
    {
        return passiveAbiOwned;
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
        // saveData = dataManagerJson.Load(data);
    }

    IEnumerator LoadData()
    {
        if (!GameServiceManager.Instance.isResumeGame) yield break;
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
				useCtrl.Init(useItem.GetFindOwner()?.GetOwner(),slot.GetItem(),slot);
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
}

    [System.Serializable]
	public class FindOwnerInventoryPlane : IFindEffectOwner
	{
		public IOwnerEffect GetOwner()
		{
			return PlaneController.Instance;
		}
	}