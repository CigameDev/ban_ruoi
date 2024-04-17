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
        string des = I2.Loc.LocalizationManager.GetTranslation("DropItem/Missile");
        UIManager.Instance.SpawnDropItemText(des);
    }
}
