using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldAbsorptionDamage : MonoBehaviour
{
    public HealthManager parentHealthManager;

    public CharacterStatComponent characterStats;

    public HealthManager healthManager;

    public HpElite hpElite;

    public float percentHP;

    protected StatModifier hpModifier;

    // Start is called before the first frame update
    void Start()
    {
        var hp = percentHP * parentHealthManager.configuration.maxHealth;
        SetHPMax(hp);
        hpElite.gameObject.SetActive(true);
        hpElite.SetValueHealthBar(hp);
    }

    private void OnEnable()
    {
        if (healthManager != null)
        {
            healthManager.hit += Hited;
            healthManager.died += ShieldBreak;
            healthManager.hitVisualized += HitVisualized;
            var hp = percentHP * parentHealthManager.configuration.maxHealth;
            SetHPMax(hp);
            hpElite.gameObject.SetActive(true);
            hpElite.SetValueHealthBar(hp);
        }
    }

    private void ShieldBreak(HealthManager health)
    {
        hpElite.gameObject.SetActive(false);
        gameObject.SetActive(false);
    }

    private void Hited(DamageCalculator.DamageResult damageResult)
    {
        hpElite.SetValueHealthBar(healthManager.configuration.currentHealth / healthManager.configuration.maxHealth);
        if (damageResult.isCritical)
        {
            VfxManager.instance.SpawnVFXCrit(transform.position);
        }
    }

    private void HitVisualized(Vector3 pos)
    {
        //VfxManager.instance.hit
    }

    private void OnDisable()
    {
        if (healthManager != null)
        {
            healthManager.hit -= Hited;
            healthManager.died -= ShieldBreak;
            healthManager.hitVisualized -= HitVisualized;
        }
    }

    public void SetHPMax(float hp) // minions and meteor, relative enemy
    {
        if (healthManager != null)
        {
            healthManager.Init(characterStats);
            healthManager.SetMaxHp(hp);
            healthManager.configuration.Init();
        }
    }
}
