using com.ootii.Messages;
using DG.Tweening;
using MoreMountains.Feedbacks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TrapBase : EnemyController, ICharacter, IDamager
{
    /*public CharacterEvents characterEvents;

    public DamageEffectManager damageEffectManager;

    public CharacterStatComponent characterStats;

    public HealthManager healthManager;*/

    [SerializeField] protected float speed;
    private float localScale;
    private float scale;
    private bool _isLive; //prevent multi trigger enter & recycle

    protected float shakeTimer = -1;
    //private bool canMove = true;

    public TrailRenderer trailRenderer;
    float originalTrailWidth = 1f;

    protected void Awake()
    {
        localScale = this.transform.localScale.x;
        if(trailRenderer!=null)
        {
            originalTrailWidth = trailRenderer.startWidth;
        }
    }

    protected void OnEnable()
    {
        if (healthManager != null)
        {
            healthManager.hit += HitedEnemy;
            healthManager.died += RecycleTrap;
            healthManager.died += OnTrapDestroy;
            healthManager.hitVisualized += HitVisualized;
        }
        
        //speed += UnityEngine.Random.Range(-0.3f, 0.3f);
        scale = localScale * (1 + UnityEngine.Random.Range(-0.2f, 0.1f));
        this.gameObject.transform.localScale = Vector3.one * scale;
        if(trailRenderer != null)
        {
            trailRenderer.startWidth =  originalTrailWidth*  scale;
        }
        canMove = true;
        _isLive = true;
    }

    private void OnDisable()
    {
        _isLive = false;
        if (healthManager != null)
        {
            healthManager.hit -= HitedEnemy;
            healthManager.died -= RecycleTrap;
            healthManager.died -= OnTrapDestroy;
            healthManager.hitVisualized -= HitVisualized;
            healthManager.SetRecycle();
        }
        
        if (damageModifier != null) characterStats.RemoveBuff(damageModifier);
        if (hpModifier != null) characterStats.RemoveBuff(hpModifier);
        damageModifier = null;
        hpModifier = null;
        base.transform.DOKill();
        if (trailRenderer != null) trailRenderer.Clear();
    }

    public new void UpdateHP(float HpMul)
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
    private new void Move()
    {
        transform.Translate(Vector2.down * speed * Time.deltaTime);
    }

    protected void RecycleTrap(HealthManager health)
    {
        if (!_isLive) return;
        GenEnemy.Instance.RemoveFromListEnemies(this);
        characterEvents.ActionDied();
        base.gameObject.Recycle();
        GenTrapEnemy.Instance.CheckEndWaveTrap();
    }

    private void OnTrapDestroy(HealthManager health)
    {
        Manager.Instance.currentEnemyDie++;
        SpawnItem();
        Debug.Log("trap destroy");
        if(mmOnTrapDestroy != null)
        {
            mmOnTrapDestroy.PlayFeedbacks();
        }
    }
    public MMFeedbacks mmOnTrapDestroy;
    

    public new void HitedEnemy(DamageCalculator.DamageResult damageResult)
    {
    }

    public new void HitVisualized(Vector3 position)
    {
        characterEvents.ActionHitVisualized(position);
    }

    public new CharacterStatComponent GetCharacterStats()
    {
        return characterStats;
    }

    public new HealthManager GetHealthManager()
    {
        return healthManager;
    }

    protected void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("OutZone"))
        {
            RecycleTrap(healthManager);
            _isLive = false;
            //Debug.Log($"Trap outzone {gameObject.transform.GetInstanceID()}");
        }
    }

    public new CharacterStatComponent GetOwner()
    {
        return characterStats;
    }

    public new void SetOwner(CharacterStatComponent characterStatComponent)
    {
        characterStats = characterStatComponent;
        // Debug.LogError("Trap should not has owner");
    }

    private void Frozen(CharacterStatComponent source, Vector3 pos)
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
