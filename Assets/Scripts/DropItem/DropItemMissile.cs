using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropItemMissile : UbhShotCtrl, IDropItemBehaviour
{
    public CharacterStatComponent weaponStats;

    public void ApplyItem(EffectDropItem dropItem, CharacterStatComponent target)
    {
        weaponStats = target;
        StartShotRoutine();

        //VfxManager.instance.SpawnReceiAbiVfx(PlaneController.Instance.transform.position);
        VfxManager.instance.SpawnReceiAbiVfxTf(PlaneController.Instance.transform);
        UIManager.Instance.SpawnDropMissile();
    }
}

[System.Serializable]
public class CustomStatDropItemMissileDamage : ICustomHandleStat
{
    public bool IsCustomHandle(StatType statType)
    {
        return statType == StatType.damage;
    }

    public float GetStatValue(StatType statType, CharacterStatComponentAgent characterStatComponentAgent)
    {
        characterStatComponentAgent.IsSkipCustomHandle = true;
        var valueDamage = characterStatComponentAgent.GetStatValue(StatType.damage);
        var abilityDamageBonus = PlaneController.Instance.GetOwner().GetStatValue(StatType.damageMissileDropItem);
        var finalValue = valueDamage * (1f + abilityDamageBonus);
        characterStatComponentAgent.IsSkipCustomHandle = false;
        return finalValue;
    }
}
