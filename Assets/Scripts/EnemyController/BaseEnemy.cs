using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseEnemy : MonoBehaviour
{
    public EnemySettings enemySettings;

    public float maxHp;

    public float _Hp;

    public GameObject chainLightning;

    public GameObject beenStruck;

    [HideInInspector] public List<WeaponEffect> currentEffects = new();

    [HideInInspector] public float speedMultiplier = 0;

    [HideInInspector] public float dmgMultiplier = 0;

    [HideInInspector] public float dmgOvertime = 0;

    [HideInInspector] public bool isFrozen;

    [HideInInspector] public EnemyIdle idleState = new EnemyIdle();

    [HideInInspector] public EnemyAtk atkState = new EnemyAtk();

    [HideInInspector] public EnemyMove moveState = new EnemyMove();

    [HideInInspector] public EnemyStates checkCurState;

    public SpriteRenderer _spriteRenderer;

    private EnemyState currentState;

    public GameObject vfxRadiant;

    public GameObject vfxCorrosive;

    public GameObject vfxFrozen;

    // Start is called before the first frame update
    protected virtual void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (currentState != null)
        {
            currentState.OnUpdate();
        }
    }


    public virtual void TakeSlowEffect(CharacterStatComponent source)
    {
        currentEffects.Add(WeaponEffect.Slow);
    }

    public virtual void TakeRadiantEffect(CharacterStatComponent source)
    {
        currentEffects.Add(WeaponEffect.Radiant);
    }

    public virtual void TakeCorrosiveEffect(CharacterStatComponent source)
    {
        if (!gameObject.activeSelf) return;
        currentEffects.Add(WeaponEffect.Corrosive);
    }

    IEnumerator StartCorrosiveDmg(CharacterStatComponent source)
    {
        if (!gameObject.activeSelf) yield break;
        while(_Hp > 0)
        {
            yield return new WaitForSeconds(1f);
           // _Hp -= dmgOvertime;
        }
    }

    public virtual void TakeFrozenEffect(CharacterStatComponent source)
    {
        if (!gameObject.activeSelf) return;
        currentEffects.Add(WeaponEffect.Frozen);
        var time = 1f;
        isFrozen = true;
        if(vfxFrozen == null) vfxFrozen = VfxManager.instance.SpawnFrozenVfx(transform.position);
        StartCoroutine(UnFreezeCo(time, source));
    }

    IEnumerator UnFreezeCo(float time, CharacterStatComponent source)
    {
        if (!gameObject.activeSelf) {
            UnFreeze(source);
            
            yield break; 
        }
        //AnimSetBool("isFreezing", true);
        if (!isFrozen)
            yield break;

        yield return new WaitForSeconds(time);
        UnFreeze(source);
    }

    void UnFreeze(CharacterStatComponent source)
    {
        VfxManager.instance.RecycleVfx(vfxFrozen);
        if (!isFrozen)
            return;
        isFrozen = false;
        var effectIndex = currentEffects.FindIndex(e => e == WeaponEffect.Frozen);
        if (effectIndex >= -1) currentEffects.RemoveAt(effectIndex);
        //AnimSetBool("isFreezing", false);
        DamageAfterFreeze(source);
    }

    protected virtual void DamageAfterFreeze(CharacterStatComponent source) { }

    public void TakeElectricEffect(CharacterStatComponent source)
    {
        if(beenStruck != null)
        {
            Instantiate(beenStruck, transform);
        }
        if (chainLightning != null)
        {
            var lightningObj = Instantiate(chainLightning, transform.position, Quaternion.identity);
            if(lightningObj.TryGetComponent(out ChainLightning chainLightningComp))
            {
                chainLightningComp.source = source;
            }
        }
    }

    public void ResetAllEffect()
    {
        currentEffects.Clear();
        isFrozen = false;
        speedMultiplier = 0;

        dmgMultiplier = 0;

        dmgOvertime = 0;
        if (_spriteRenderer != null) {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }
        if (_spriteRenderer != null) _spriteRenderer.color = Color.white;
    }

    public void ChangeState(EnemyState newState)
    {
        if (currentState != null)
        {
            currentState.OnExit();
        }
        currentState = newState;
        newState.UpdateState();
        checkCurState = newState.state;
        currentState.OnEnter(this);
    }

    public void ChangeState(EnemyStates state)
    {
        if (currentState != null)
        {
            currentState.OnExit();
        }
        var newState = currentState;
        switch (state)
        {
            case EnemyStates.Idle:
                newState = idleState;
                break;
            case EnemyStates.Atk:
                newState = atkState;
                break;
            case EnemyStates.Move:
                newState = moveState;
                break;
        }
        currentState = newState;
        currentState.UpdateState();
        currentState.OnEnter(this);
        checkCurState = state;
    }
}
