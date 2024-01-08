using com.ootii.Messages;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrapBase : BaseEnemy, ICharacter, IDamager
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
    private bool canMove = true;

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
        if (damageEffectManager != null)
        {
            damageEffectManager.actionOnFrozen += Frozen;
            damageEffectManager.actionOnUnFrozen += UnFrozen;
        }
        //speed += UnityEngine.Random.Range(-0.3f, 0.3f);
        scale = localScale * (1 + UnityEngine.Random.Range(-0.2f, 0.1f));
        this.gameObject.transform.localScale = Vector3.one * scale;
        canMove = true;
    }

    private void OnDisable()
    {
        if (healthManager != null)
        {
            healthManager.hit -= HitedEnemy;
            healthManager.died -= RecycleTrap;
            healthManager.hitVisualized -= HitVisualized;
        }
        if (damageEffectManager != null)
        {
            damageEffectManager.actionOnFrozen -= Frozen;
            damageEffectManager.actionOnUnFrozen -= UnFrozen;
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
        if (canMove)
        {
            Move();
        }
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

    private void Frozen(CharacterStatComponent source)
    {
        canMove = false;
    }

    private void UnFrozen(CharacterStatComponent source)
    {
        canMove = true;
        DamageAfterFreeze(source);
    }

    private void DamageAfterFreeze(CharacterStatComponent source)
    {
        var damageResult = DamageCalculator.DamageCalculation(source, characterStats);
        //HitedEnemy(damageResult);
        healthManager.TakeDamage(damageResult.damageAmount, transform.position, source.alignmentProvider, damageResult);
    }
}
