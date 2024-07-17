using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using DamageNumbersPro;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using DG.Tweening;

public class HealthManager : MonoBehaviour
{
    public ShieldPlayer shieldPlayer;
    public ImmortalManager immortalManager;
    public FlickerManager flickerManager;
    private bool canTakeDamage = true;
    public EnemyType enemyType;

    public bool CanTakeDamage
    {
        get { return canTakeDamage; }
        set { canTakeDamage = value; }
    }

    public MMF_Player fbRecover;
    public DamageNumber healthRecoverText;
    public Transform textRecoverPos;

    /// <summary>
    /// The Damageable object
    /// </summary>
    public Damageable configuration;

    /// <summary>
    /// Gets whether this <see cref="HealthManager" /> is dead.
    /// </summary>
    /// <value>True if dead</value>
    public bool isDead
    {
        get { return configuration.isDead; }
    }

    /// <summary>
    /// Occurs when damage is taken
    /// </summary>
    public event Action<DamageCalculator.DamageResult> hit;

    /// <summary>
    /// Event that is fired when this instance is removed, such as when pooled or destroyed
    /// </summary>
    public event Action<HealthManager> removed;

    /// <summary>
    /// Event that is fired when this instance is killed
    /// </summary>
    public event Action<HealthManager> died;

    public event Action<Vector3> hitVisualized;

    /// <summary>
    /// The position of the transform
    /// </summary>
    public virtual Vector3 position
    {
        get { return transform.position; }
    }

    private CharacterStatComponent _characterStats;
    bool init = false;

    public void Init(CharacterStatComponent characterStats)
    {
        if (_characterStats != null)
        {
            _characterStats.OnStatChanged -= OnStatsChanged;
        }

        _characterStats = characterStats;
        configuration.alignment = characterStats.alignment;
        SetMaxHp(characterStats.GetStatValue(StatType.maxHp));
        if (!init)
        {
            configuration.Init();
            configuration.died -= OnConfigurationDied;
            configuration.died += OnConfigurationDied;
        }
        if(characterStats.statSettings != null && characterStats.statSettings.hpThresholds != null && characterStats.statSettings.hpThresholds.Count > 0)
        {
            configuration.listHPThreshold = characterStats.statSettings.hpThresholds;
        }
        _characterStats.OnStatChanged += OnStatsChanged;
        init = true;
    }

    public void Revive()
    {
        configuration.currentHealth = configuration.maxHealth;
    }

    private void OnDisable()
    {
        if (_characterStats != null)
        {
            _characterStats.OnStatChanged -= OnStatsChanged;
        }
        configuration.died -= OnConfigurationDied;
        init = false;
    }
    private void OnStatsChanged(StatType statType)
    {
        if (statType == StatType.maxHp)
        {
            var oldMaxHp = configuration.maxHealth;
            var newMaxHp = (int)_characterStats.GetStatValue(StatType.maxHp);
            // SetMaxHp(newMaxHp);
            configuration.maxHealth = (int)newMaxHp;
            ChangeHp(newMaxHp - oldMaxHp, -1); //-1 make health not apply recovery bonus
        }
        else if (statType == StatType.all)
        {
            var newMaxHp = (int)_characterStats.GetStatValue(StatType.maxHp);
            configuration.maxHealth = (int)newMaxHp;
            configuration.SetHealth(configuration.currentHealth); //raise update
        }
    }

    public void SetMaxHp(float maxHp)
    {
        configuration.SetMaxHealth(maxHp);
    }

    public float MaxHp => configuration.maxHealth;

    [Button]
    public void ChangeHp(float amountChange, float bonusRecovery = 0f)
    {
        if (amountChange > 0 && bonusRecovery >= 0) //negative ignore bonus heal
        {
            //apply bonus heal
            var bonusHeal = bonusRecovery + _characterStats.GetStatValue(StatType.healBonus);
            amountChange += amountChange * bonusHeal;
        }

        var newHealth = Mathf.Min(configuration.currentHealth + amountChange, MaxHp);
        if (amountChange > 0)
        {
            if (fbRecover != null)
            {
                fbRecover.PlayFeedbacks();
            }
        }

        if (newHealth != configuration.currentHealth)
        {
            if (newHealth > configuration.currentHealth)
            {
                if (healthRecoverText != null)
                {
                    healthRecoverText.Spawn(
                        textRecoverPos != null ? textRecoverPos.position : transform.position
                        , $"+{(int)(newHealth - configuration.currentHealth)}"
                        , textRecoverPos != null ? textRecoverPos : transform);
                }
            }

            configuration.SetHealth(newHealth);
        }
    }

    /// <summary>
    /// Takes the damage and also provides a position for the damage being dealt
    /// </summary>
    /// <param name="damageValue">Damage value.</param>
    /// <param name="damagePoint">Damage point.</param>
    /// <param name="alignment">Alignment value</param>
    public virtual void TakeDamage(float damageValue, Vector3 damagePoint, IAlignmentProvider alignment,
        DamageCalculator.DamageResult damageResult)
    {
        if (!CanTakeDamage) return;
        if (shieldPlayer != null && shieldPlayer.shield == true) return;

        if (immortalManager != null)
        {
            if (immortalManager.notHit || immortalManager.endWave)
            {
                return;
            }
            else if (immortalManager.notHit == false)
            {
                immortalManager.TriggerCountDownNotHit();
                if (flickerManager != null)
                {
                    float timeFlicker = immortalManager.CountDownNotHit;
                    flickerManager.TriggerFlicker(timeFlicker);
                }
            }
        }


        HealthChangeInfo info;
        configuration.TakeDamage(damageValue, alignment, out info);
        hit?.Invoke(damageResult);

        MMEventManager.TriggerEvent(DamageSpawnEvent.GetInstance(damagePoint, damageResult));

        if (hitVisualized != null && !damageResult.isDamageOverTime)
        {
            hitVisualized(damagePoint);
        }
    }

    /// <summary>
    /// Kills this damageable
    /// </summary>
    protected virtual void Kill()
    {
        HealthChangeInfo healthChangeInfo;
        configuration.TakeDamage(configuration.currentHealth, null, out healthChangeInfo);
    }


    /// <summary>
    /// Removes this damageable without killing it
    /// </summary>
    public virtual void Remove()
    {
        // Set health to zero so that this behaviour appears to be dead. This will not fire death events
        configuration.SetHealth(0);
        OnRemoved();
    }

    /// <summary>
    /// Fires kill events
    /// </summary>
    void OnDeath()
    {
        if (died != null)
        {
            ShakeCamOnDeath();
            died(this);
        }
    }

    void ShakeCamOnDeath()
    {
        switch (enemyType)
        {
            case EnemyType.Swarm:
                Camera.main.transform.DOShakePosition(0.03f, 0.05f);
                break;

            case EnemyType.Single:
                Camera.main.transform.DOShakePosition(0.5f, 0.3f);
                break;

            case EnemyType.Boss:
                Camera.main.transform.DOShakePosition(0.5f, 0.5f);
                break;
            case EnemyType.Trap:
                Camera.main.transform.DOShakePosition(0.4f, 0.1f);
                break;
        }
    }

    /// <summary>
    /// Fires the removed event
    /// </summary>
    void OnRemoved()
    {
        if (removed != null)
        {
            removed(this);
        }
    }

    /// <summary>
    /// Event fired when Damageable takes critical damage
    /// </summary>
    void OnConfigurationDied(HealthChangeInfo changeInfo)
    {
        OnDeath();
        Remove();
    }

    public void SetRecycle()
    {
        init = false;
    }
}

[System.Serializable]
public class DamageSpawnEvent
{
    public Vector3 pos;
    public DamageCalculator.DamageResult damageInfo;

    private DamageSpawnEvent()
    {
    }

    private static DamageSpawnEvent _damageSpawnEvent;

    public static DamageSpawnEvent GetInstance(Vector3 positionDmg, DamageCalculator.DamageResult dmgInfo)
    {
        if (_damageSpawnEvent == null)
        {
            _damageSpawnEvent = new DamageSpawnEvent();
        }

        _damageSpawnEvent.damageInfo = dmgInfo;
        _damageSpawnEvent.pos = positionDmg;
        return _damageSpawnEvent;
    }
}