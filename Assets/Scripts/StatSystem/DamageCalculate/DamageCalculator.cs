using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DamageCalculator
{
    public class DamageResult
    {
        public CharacterStatComponent caster;
        public CharacterStatComponent target;

        public float damageAmount;
        public int damageBlockedActively;
        public int damageBlockedPassively;
         
        public bool isActivelyBlocked;
        public bool isDamageOverTime;
        public bool isCritical;
    }

    public static DamageResult DamageCalculation(CharacterStatComponent casterCharComp, CharacterStatComponent targetCharComp, WeaponEffect effect = WeaponEffect.None, bool isDamageOverTime = false)
    {
        DamageResult result = new DamageResult { caster = casterCharComp, target = targetCharComp, damageAmount = casterCharComp.GetStatValue(StatType.damage), isDamageOverTime = isDamageOverTime };

        //if (isDamageOverTime) result.damageAmount = AddDamageOverTimeBonus(casterCharComp, result.damageAmount);

        //armor
        var armor = targetCharComp.GetStatValue(StatType.armor);
        result.damageAmount = Mathf.Max(result.damageAmount - armor,0f);
        
        if (result.caster.GetUnityType() == UnitType.Player)
        {
            float dmgBonusOnBoss = casterCharComp.GetStatValue(StatType.dmgBoss);
            if (dmgBonusOnBoss != 0 && IsBoss(result.target.GetUnityType()))
            {
                result.damageAmount *= (1f + dmgBonusOnBoss);
            }
        }
        float CriticalHitChance = GetCriticalHitChance(casterCharComp);
        float CriticalHitPower = casterCharComp.GetStatValue(StatType.criticalDamage);
        if (IsDamageCrit(CriticalHitChance))
        {
            result.damageAmount = HandleCriticalDamage(result.damageAmount, CriticalHitPower);
            result.isCritical = true;
        }

        if (result.damageAmount > 0) result.damageAmount = HandleResistances(casterCharComp, targetCharComp, result.damageAmount);

        float damageReceiveMulti = targetCharComp.GetStatValue(StatType.damageReceivedMultiplier);
        if (damageReceiveMulti != 0)
        {
            result.damageAmount *= (1f + damageReceiveMulti);
        }
        //if (result.damageAmount > 0) HandleStatEffects(casterCharComp, targetCharComp, abilityRank, effectRank, result);

        /*if (result.isActivelyBlocked)
        {
            CombatEvents.Instance.OnDamageBlocked(result);
        }*/

        return result;
    }

    private static bool IsBoss(UnitType targetUnitType)
    {
        return targetUnitType == UnitType.EnemyBoss;
    }

    private static float GetCriticalHitChance(CharacterStatComponent casterEntity)
    {
        if (casterEntity == null) return 0;
        float value = casterEntity.GetStatValue(StatType.criticalRate);
        
        if (value > 100)
        {
            value = 100;
        }

        return value;
    }

    private static bool IsDamageCrit(float criticalChance)
    {
        if (!(criticalChance > 0)) return false;
        float result = Random.Range(0, 100);
        return result <= criticalChance;
    }
    private static float HandleCriticalDamage(float damage, float criticalHitPower)
    {
        var finalCriticalHitPower = criticalHitPower;
        damage *= finalCriticalHitPower;

        return damage;
    }

    private static float HandleResistances(CharacterStatComponent casterCharComp, CharacterStatComponent targetEntity, float damage)
    {
        float resistancePercent = targetEntity.GetStatValue(StatType.damageReduce);
        
        //reduce dmg from boss stats
        if (IsBoss(casterCharComp.GetUnityType()) && targetEntity.GetUnityType() == UnitType.Player)
        {
            resistancePercent += targetEntity.GetStatValue(StatType.dmgBossReduce);
        }
        
        float penetrationPercent = casterCharComp.GetStatValue(StatType.penetration);  // For penetrations
        //Debug.Log($"penetrationPercent {penetrationPercent} casterCharComp {casterCharComp.gameObject.name}");
        var finalBaseTypeRES = resistancePercent - penetrationPercent;
        if (finalBaseTypeRES <= 0) return damage;
        //if (finalBaseTypeRES < 0) finalBaseTypeRES = 0;
        
        finalBaseTypeRES = 1 - finalBaseTypeRES;
        if (finalBaseTypeRES < 0) finalBaseTypeRES = 0;
        damage *= finalBaseTypeRES;

        return damage;
    }
}
