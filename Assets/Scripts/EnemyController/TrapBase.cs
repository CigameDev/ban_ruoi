using com.ootii.Messages;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrapBase : MonoBehaviour, ICharacter, IDamager
{
    public CharacterEvents characterEvents;

    public DamageEffectManager damageEffectManager;

    public CharacterStatComponent characterStats;

    public HealthManager healthManager;

    [SerializeField] protected float speed;
    private float localScale;
    private float scale;

    protected float shakeTimer = -1;

    private StatModifier damageModifier;
    private StatModifier hpModifier;

    protected void Awake()
    {
        localScale = this.transform.localScale.x;
    }

    protected void OnEnable()
    {
        if (healthManager != null)
        {
            healthManager.hit += HitedEnemy;
            healthManager.died += RecycleTrap;
            healthManager.hitVisualized += HitVisualized;
        }
        if (characterEvents != null)
        {
            damageEffectManager.actionOnCorrosive += TakeCorrosiveEffect;
            damageEffectManager.actionOnRadiant += TakeRadiantEffect;
            damageEffectManager.actionOnUnFrozen += DamageAfterFreeze;
        }
        //speed += UnityEngine.Random.Range(-0.3f, 0.3f);
        scale = localScale * (1 + UnityEngine.Random.Range(-0.2f, 0.1f));
        this.gameObject.transform.localScale = Vector3.one * scale;
    }

    private void OnDisable()
    {
        if (healthManager != null)
        {
            healthManager.hit -= HitedEnemy;
            healthManager.died -= RecycleTrap;
            healthManager.hitVisualized -= HitVisualized;
        }
        if (characterEvents != null)
        {
            damageEffectManager.actionOnCorrosive -= TakeCorrosiveEffect;
            damageEffectManager.actionOnRadiant -= TakeRadiantEffect;
            damageEffectManager.actionOnUnFrozen -= DamageAfterFreeze;
        }
        if (damageModifier != null) characterStats.RemoveBuff(damageModifier);
        if (hpModifier != null) characterStats.RemoveBuff(hpModifier);
        damageModifier = null;
        hpModifier = null;
        base.transform.DOKill();
    }

    public void UpdateHP(float HpMul)
    {
        if (HpMul <= 0) HpMul = 1;
        if (characterStats.stats.Count <= 0) characterStats.CharacterStatInit();
        hpModifier = new StatModifier(HpMul, StatModType.PercentMult, StatType.maxHp, this);
        characterStats.AddBuff(hpModifier);
        if (healthManager != null)
        {
            healthManager.Init(characterStats);
        }
    }

    public void UpdatePower(float dmgMul)
    {
        if (damageModifier == null)
        {
            damageModifier = new StatModifier(dmgMul, StatModType.PercentMult, StatType.damage, this);
            characterStats.AddBuff(damageModifier);
        }
    }

    public void SetSpeed(float s)
    {
        speed = s;
    }

    private void Update()
    {
        Move();
    }
    private void Move()
    {
        transform.Translate(Vector2.down * speed * Time.deltaTime);
    }

    protected void RecycleTrap(HealthManager health)
    {
        characterEvents.ActionDied();
        base.gameObject.Recycle();
        GenTrapEnemy.Instance.CheckEndWaveTrap();
    }

    public void HitedEnemy(DamageCalculator.DamageResult damageResult)
    {
    }

    public void HitVisualized(Vector3 position)
    {
        characterEvents.ActionHitVisualized(position);
    }

    public void TakeRadiantEffect(CharacterStatComponent source)
    {
        StartCoroutine(DamageOverTime(source, WeaponEffect.Radiant));
    }

    public void TakeCorrosiveEffect(CharacterStatComponent source)
    {
        StartCoroutine(DamageOverTime(source, WeaponEffect.Corrosive));
    }

    private void DamageAfterFreeze(CharacterStatComponent source)
    {
        var damageResult = DamageCalculator.DamageCalculation(source, characterStats);
        //HitedEnemy(damageResult);
        healthManager.TakeDamage(damageResult.damageAmount, transform.position, source.alignmentProvider, damageResult);
    }

    private IEnumerator DamageOverTime(CharacterStatComponent source, WeaponEffect weaponEffect)
    {
        var dot = characterStats.GetStatValue(StatType.damageOverTime);
        var weaponDmg = source.GetStatValue(StatType.damage);
        var dmgAmount = weaponDmg * dot;
        DamageCalculator.DamageResult dmgResult = new DamageCalculator.DamageResult { caster = source, target = characterStats, damageAmount = dmgAmount, isDamageOverTime = true };
        while (dot > 0)
        {
            healthManager.TakeDamage(dmgAmount, transform.position, source.alignmentProvider, dmgResult);
            dot = characterStats.GetStatValue(StatType.damageOverTime);
            yield return new WaitForSeconds(1f);
        }
        switch (weaponEffect)
        {
            case WeaponEffect.Radiant:
                damageEffectManager.ActionEndRadiant(source);
                break;
            case WeaponEffect.Corrosive:
                damageEffectManager.ActionEndCorrosive(source);
                break;
        }

    }

    public CharacterStatComponent GetCharacterStats()
    {
        return characterStats;
    }

    public HealthManager GetHealthManager()
    {
        return healthManager;
    }

    protected void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("OutZone"))
        {
            base.gameObject.Recycle();
            GenTrapEnemy.Instance.CheckEndWaveTrap();
        }
    }

    public CharacterStatComponent GetOwner()
    {
        return characterStats;
    }
}
