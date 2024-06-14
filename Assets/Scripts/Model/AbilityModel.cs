using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;
using Sirenix.OdinInspector;
using SpaceShip.SO_Data;
using SpaceShip.Core;
using ScriptableObjectArchitecture;
using com.ootii.Messages;
using JetBrains.Annotations;
using UnityEngine.Serialization;

public enum AbilityPiority
{
    Low,
    Medium,
    High,
    Highest
}

[Serializable]
public class ExpConfig
{
    public string Label => $"Level: {level} - Wave: {wave}";
    public int level;
    public int wave;
    public float expReward;

    public ExpConfig(int l, int w, float e)
    {
        level = l;
        wave = w;
        expReward = e;
    }
}


[Serializable]
public class AbilityItem : BaseGameData, ICardData
{
#if UNITY_EDITOR
    public string Label => $"[{id} - {name}]" +
                           (abilityTag == AbilityTags.Passive && passiveMatchingWithAttackIds != null
                               ? "Evo : "+String.Join(",",passiveMatchingWithAttackIds.Select(x => x.ToString()))
                               : "");
#endif
    [BoxGroup("Info")] public string sprite;

    [ES3NonSerializable] [BoxGroup("Info")]
    public Sprite imageSprite;

    [BoxGroup("Info")] public string description;
    [BoxGroup("Config")] public int[] passiveMatchingWithAttackIds;
    [BoxGroup("Config")] public int[] requiredId;
    [BoxGroup("Config")] public int limit;
    [BoxGroup("Config")] public int unlockAt;
    [BoxGroup("Config")] public AbilityPiority piority;
    [BoxGroup("Config")] public string tag;
    [BoxGroup("Config")] public AbilityTags abilityTag;
    [BoxGroup("Config")] public AbilityType abilityType;
    [BoxGroup("Config")] public string nameCodeI2;
    [BoxGroup("Config")] public PlaneAttackPartern atkPartern;

    [BoxGroup("Config")] public List<AbilitiParams> abilitiParams;
    [BoxGroup("Config")] public List<StatModifier> statModifiers;

    public string upgrade = "";

    public List<AbilityUpgradeConfig> abilityUpgradeConfigs;
    [SerializeReference][ES3NonSerializable]
    public IAbilityEffect abilityEffect;
    public bool acquired;

    public int GetUpgradeLevel()
    {
        if (string.IsNullOrWhiteSpace(upgrade.Trim()))
        {
            return 0;
        }

        var arrayUpgrade = upgrade.Split(",");
        return arrayUpgrade.Length;
    }

    public IEnumerable<string> GetUpgradeLog()
    {
        if (string.IsNullOrWhiteSpace(upgrade))
        {
            yield break;
        }

        foreach (var upgradeId in upgrade.Split(","))
        {
            if (!string.IsNullOrWhiteSpace(upgradeId))
            {
                yield return upgradeId;
            }
        }
    }

    public void RecordUpgrade(string upgradeId)
    {
        if (upgrade.IndexOf(upgradeId) >= 0)
        {
            //when restore should not record
            return;
        }
        upgrade = upgrade.Trim();
        if (upgrade.Length > 0)
        {
            upgrade += ",";
        }

        upgrade += upgradeId;
    }

    #region implement icard data

    public string GetName()
    {
        return name;
    }

    public string GetNameCodeI2()
    {
        return nameCodeI2;
    }

    public string GetDescription()
    {
        return description;
    }

    public IEnumerable<AbilitiParams> GetAbilityParam()
    {
        return abilitiParams;
    }

    public Sprite GetImageSprite()
    {
        return imageSprite;
    }

    public object GetSourceData()
    {
        return this;
    }

    public int GetId()
    {
        return id;
    }

    #endregion

    [Button]
    private void TestClaimAbility()
    {
        if (this.abilityTag == AbilityTags.Shooter &&
            Manager.Instance.GetSelectedAbilities().FirstOrDefault(x => x.id == id) != null)
        {
            return;
        }
        Manager.Instance.UpdateSelectedAbilities(this);
        PlaneController.Instance.SetControllPlayer(false);
        PlaneController.Instance.SetControllPlayer(true);
    }
}

[System.Serializable]
public class AbilityUpgradeConfig
{
    public string Label =>
        $"x{abilityUpgradeOptions.Count} {string.Join(" ", abilityUpgradeOptions.Select(x => x.name.Split("_").Last()))}";

    [InlineEditor]
    public List<AbilityUpgrade> abilityUpgradeOptions;
}


[Serializable]
public class AbilitiParams
{
    public AbilitiParamsKey key;
    public float valueAbilitiParams;
}


[Serializable]

public class SaveLevelData
{
    public float pickedGold;
    public float hp;
    public List<AbilityItem> listAbilities;
    public int mapId;
    public int waveId;
    public float exp;
    public float level;
    public float expRemain;
    public bool canRevive = true;
    public bool isRevivePopup = false;
}


public enum WeaponEffect
{
    None,
    Radiant,
    Frozen,
    Corrosive,
    Shock,
    Burn,
    Slow,
    Stun
}

public enum WeaponType
{
    Undefined,
    Normal,
    Blast,
    Star,
    Meteor,
    Laser,
    Circle,
    Missile
}

public enum AbilityTags
{
    None,
    AttackPartern,
    PowerUp,
    Blast,
    Gather,
    BulletMod,
    Laser,
    Star,
    Guardian,
    Meteor,
    Stacking,
    ReactiveArmor,
    Missile,
    Circle,
    Special,
    Shooter,
    Passive
}
public enum AbilityType
{
    None,
    Attack,
    Passive,
    Special,
    MotherShip
}
public enum PlaneAttackPartern
{
    undefined,
    Spread,
    Focus,
    Twist,
    Parralel,
    Crossing,
    Gatling,
    Shotgun,
    Laser,
    Blade,
    Pong
}
public enum AbilitiParamsKey
{
    None,
    TimeImmortal,
    CountDown,
    PercentDamage,
    DamageIncrease,
    DamageReduce,
    AtkSpeedIncrease,
    CritRateIncrease,
    CritDamageIncrease,
    MaxHpIncrease,
    RecoverHP,
    RecoverEnergy,
    ExpIncrease,
    SpeedReduce,
    SizeReduce
}

[Serializable] 
public class AnimEventModifyData
{
    public string animationName;
    public string eventName;
    public int key;
    [Range(0, 1)]
    public float fireAt;
}

public enum BulletSize
{
    Small,
    Medium,
    Large
}

[Serializable]
public class DropItem:BaseGameData
{
    [InlineEditor]
    public EffectItem item;
    public string key;
    public List<DropItemRateMultiple> dropItemRates;

}

[Serializable] 
public class DropItemRateMultiple
{
    public EnemyRank enemyRank;
    public float multiple;
}

[Serializable]

public class DropItemRateByLevel:BaseGameData
{
    public int level;
    public List<DropItemConfig> listDropItemConfig;
}

[Serializable]
public class DropItemConfig
{
    public string key;
    public EffectItem item;
    public float rate;
    public float amountMin;
    public float amountMax;
    public float basisAmount;
    public int numberEnemyFirstDrop;
    public int numberEnemyMustDrop;
    public int numberEnemyReDrop;
    public ReDropCounterVariable redropCounter;
    [SerializeReference]
    [ListDrawerSettings(ShowIndexLabels = true)]
    public IDropItemCondition dropItemCondition;
}

[Serializable]

public class ReDropCounter
{
    public bool allowCount;
    public int count;
}

public interface IAbilityEffect
{
    public void ActiveEffect(Manager manager);

    public bool IsRecordAbilitySelect();
}

[System.Serializable]
public class ShieldEffect : IAbilityEffect
{
    public float timeActive = 5f;
    public float timeCoolDown = 6f;
    public float percentReduce = 0.1f;

    public void ActiveEffect(Manager manager)
    {
        if(!manager.planeHasShield)
        {
            manager.planeHasShield = true;
            //cho abilityShield hoat dong
            MessageDispatcher.SendMessage(EventsMessages.ACTIVATE_SHIELD);
        }
        else
        {
            manager.rateShield -= percentReduce;
        }
        Manager.Instance.timeCooldownShield = timeCoolDown * Manager.Instance.rateShield;
        Manager.Instance.timeActiveShield = timeActive;
    }

    public bool IsRecordAbilitySelect()
    {
        return true;
    }
}


[System.Serializable]
public class IncreaseEXPGainEffect : IAbilityEffect
{
    public float rateIncreaseFirst = 0.5f;
    public float rateIncreaseSubsequent = 0.1f;
    public void ActiveEffect(Manager manager)
    {
        if(manager.firstAbiIncreaseEXPgain)
        {
            manager.firstAbiIncreaseEXPgain = false;
            manager.rateExp += rateIncreaseFirst;
        }    
        else
        {
            manager.rateExp += rateIncreaseSubsequent;
        }
    }

    public bool IsRecordAbilitySelect()
    {
        return true;
    }
}

[System.Serializable]
public class IncreaseGoldGainEffect : IAbilityEffect
{
    public float rateIncreaseFirst = 0.5f;
    public float rateIncreaseSubsequent = 0.1f;
    public void ActiveEffect(Manager manager)
    {
        if(manager.firstAbiIncreaseGoldgain)
        {
            manager.firstAbiIncreaseGoldgain = false;
            manager.rateGold += rateIncreaseFirst;   
        }
        else
        {
            manager.rateGold += rateIncreaseSubsequent;
        }
    }

    public bool IsRecordAbilitySelect()
    {
        return true;
    }
}

[System.Serializable]
public class AddEffectToPlayer : IAbilityEffect
{
    [InlineEditor]
    public EffectItem effectItem;
    public bool recordAbilitySelect;
    public void ActiveEffect(Manager manager)
    {
        PlaneController.Instance.GetComponent<ReceiveEffect>().ApplyEffect(effectItem,null);
    }

    public bool IsRecordAbilitySelect()
    {
        return recordAbilitySelect;
    }

    [Button]
    private void TestActive()
    {
        ActiveEffect(Manager.Instance);
    }
    
}