using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropItemRecover : MonoBehaviour, IDropItemBehaviour
{
    public void ApplyItem(EffectDropItem dropItem, CharacterStatComponent target)
    {
        
        //VfxManager.instance.SpawnReceiAbiVfx(PlaneController.Instance.transform.position );
        VfxManager.instance.SpawnReceiAbiVfxTf(PlaneController.Instance.transform);

        string des = I2.Loc.LocalizationManager.GetTranslation("DropItem/MiniHP");
        UIManager.Instance.SpawnDropItemText(des);

        var healthManager = target.GetComponent<HealthManager>();
        if (healthManager.configuration.isAtMaxHealth) return;
        var recoverRate = dropItem.statModifiers[0].Value;
        var recoverHP = recoverRate * healthManager.configuration.maxHealth;
        // healthManager.configuration.IncreaseHealth(recoverHP);
        healthManager.ChangeHp(recoverHP);
        
    }
}
