using System.Collections.Generic;
using UnityEngine;
using System;
using System.Collections;
using Game02ToolEditor;
using com.ootii.Messages;
using ScriptableObjectArchitecture;
using MoreMountains.Tools;
using Sirenix.Serialization;
using SpaceShip.SO_Data;
using UnityEngine.Serialization;

public class Manager : MonoBehaviour, MMEventListener<SelectCardEventData>
{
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

    private System.Random rand = new();

    private System.Random randomInPool = new();

    private List<AbilityItem> listAtkParterns = new();

    private List<int> cacheAbilities = new();

    private int roll;

    private string file = "planedata.txt";

    public IDataManager dataManagerJson;

    public SaveLevelData saveData = new();

    public PlayerDataVariable playerDataVariable;

    [SerializeField] private GameObject spreadImpackEnemyVfx;
    [SerializeField] private GameObject twistImpackEnemyVfx;
    [SerializeField] private GameObject crossingImpackEnemyVfx;
    public GameObject curentImpackEnemyVfx; //default

    public static Manager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        dataManagerJson = new JsonDB(file);
    }

    private void Start()
    {
        Load();
        StartCoroutine("LoadData");
        StartCoroutine("ApplySettings");
        Input.multiTouchEnabled = false;
        AudioListener.volume = PlayerPrefs.GetFloat("Audio");
        var abilities = Resources.Load<ListAbilities>("ListAbilities");
        if (abilities != null)
        {
            listAbilities = abilities.listAbilities.GetRange(10, abilities.listAbilities.Count - 10);
            listAtkParterns = abilities.listAbilities.GetRange(0, 10);
            listAtkParterns = listAtkParterns.FindAll(a => a.abilityTag == AbilityTags.AttackPartern);
            listAbilities = listAbilities.FindAll(a => a.id > 0);
            poolLow = listAbilities.FindAll(a => a.piority == AbilityPiority.Low);
            poolMedium = listAbilities.FindAll(a => a.piority == AbilityPiority.Medium);
            poolHigh = listAbilities.FindAll(a => a.piority == AbilityPiority.High);
            poolHighest = listAbilities.FindAll(a => a.piority == AbilityPiority.Highest);
        }

        baseDamage = 1f;
        if (!GameServiceManager.Instance.isResumeGame)
            Manager.Instance.saveData.mapId = MapManager.Instance.GetCurrentMapId();
    }

    private void OnEnable()
    {
        MMEventManager.AddListener(this);
    }

    private void OnDisable()
    {
        MMEventManager.RemoveListener(this);
    }

    private void OnDestroy()
    {
        // Save();
    }

    public AbilityItem RandomAbility()
    {
        double low = 0.4f;
        double medium = 0.3f;
        double high = 0.2f;
        double highest = 0.1f;
        double min = 0;
        double max = 1f;

        List<AbilityItem> pool = new List<AbilityItem>();
        for (int i = 0; i < 1000; i++)
        {
            double randomNumber = rand.NextDouble() * (max - min) + min;
            randomNumber = 0.3;
            if (randomNumber <= low)
            {
                //Debug.Log("Low Pool");
                pool = poolLow;
                break;
            }

            else if (randomNumber <= low + medium)
            {
                //Debug.Log("Medium Pool");
                pool = poolMedium;
                break;
            }

            else if (randomNumber <= low + medium + high)
            {
                //Debug.Log("High Pool");
                pool = poolHigh;
                break;
            }
            else
            {
                //Debug.Log("Highest Pool");
                pool = poolHighest;
                break;
            }
        }

        if (pool.Count <= 0) return RandomAbility();
        if (UpgradeLevel == 2) pool = listAtkParterns; // Get list atk parterns to random at level 2
        randomInPool = new();
        var randomItem = randomInPool.Next(0, pool.Count);
        // Check required
        var ability = pool[randomItem];

        var checkRequiredIds = CheckRequiredIds(ability);
        if (!checkRequiredIds) return RandomAbility();

        return pool[randomItem];
    }

    public List<AbilityItem> GetAbilitiesFromPool()
    {
        //test specific ability
        /*if (UpgradeLevel > 1)
        {
            threeAbilities.Add(listAbilities[21]);
            cacheAbilities.Add(listAbilities[21].id);
        }*/
        if (threeAbilities.Count < 3)
        {
            if (cacheAbilities.Count > listAbilities.Count - 3 || cacheAbilities.Count > listAtkParterns.Count - 3 ||
                cacheAbilities.Count > 9) cacheAbilities.Clear();
            var ability = RandomAbility();
            var found = threeAbilities.Find(a =>  a.id == ability.id);
            var selected = selectedAbilities.FindAll(a =>  a.id == ability.id);

            var checkCache = cacheAbilities.FindIndex(i => i == ability.id);

            if (found == null && !string.IsNullOrEmpty(ability.name.ToString()) && checkCache <= -1)
            {
                if (selected.Count == 0 || selected.Count > 0 && ability.limit > 0 && selected.Count < ability.limit)
                {
                    threeAbilities.Add(ability);
                    cacheAbilities.Add(ability.id);
                }
            }

            if (roll > 1000) return threeAbilities;
            roll++;
            return GetAbilitiesFromPool();
        }
        else
        {
            return threeAbilities;
        }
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
    }

    public void UpdateSelectedAbilities(AbilityItem ability)
    {
        selectedAbilities.Add((AbilityItem)SerializationUtility.CreateCopy(ability));
        if (ability.atkPartern != PlaneAttackPartern.undefined)
        {
            PlaneController.Instance.UpdateAtkPartern(ability.atkPartern);
            UpdateVFXBulletHit(ability.atkPartern);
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
                ApplyMissileEffect(ability);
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
                foreach (var upgradeIndex in ability.GetUpgradeLog())
                {
                    ApplyShooterEffect(ability, count, Convert.ToInt32(upgradeIndex));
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

    public void UpgradeAbility(AbilityItem ability, int indexUpgrade)
    {
        ability.RecordUpgrade(indexUpgrade);
        int level = ability.GetUpgradeLevel();

        ApplyShooterEffect(ability, level - 1, indexUpgrade);
    }

    public AbilityShooterConfig abilityShooterConfig;

    private void ApplyShooterEffect(AbilityItem ability, int level = -1, int upgradeIndex = 0)
    {
        var applyAbility = abilityShooterConfig.GetAbilityShooterByID(ability.id);
        if (applyAbility != null)
        {
            var upgrade = applyAbility.abilityShooterController.GetUpgradeLevel(level, upgradeIndex);
            PlaneController.Instance.ApplyAbility(applyAbility, upgrade);
        }
    }

    public List<ICardData> AvailableAbilities()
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

    public void ApplyMissileEffect(AbilityItem ability)
    {
        var weapon = weaponEffectManager.SpawnWeapon(WeaponType.Missile, ability);
        switch (ability.id)
        {
            case 59:
                weaponEffectManager.ApplyWeaponEffect<MissileWeapon>(WeaponEffect.Corrosive, weapon);
                break;
            case 60:
                weaponEffectManager.ApplyWeaponEffect<MissileWeapon>(WeaponEffect.Frozen, weapon);
                break;
            case 61:
                weaponEffectManager.ApplyWeaponEffect<MissileWeapon>(WeaponEffect.Radiant, weapon);
                break;
            case 62:
                weaponEffectManager.ApplyWeaponEffect<MissileWeapon>(WeaponEffect.Shock, weapon);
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
        baseDamage += baseDamage * dmgMultiple;
        return baseDamage;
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
}