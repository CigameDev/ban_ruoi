using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropItemPowerUp : MonoBehaviour, IDropItemBehaviour
{
    public void ApplyItem(EffectDropItem dropItem, CharacterStatComponent target)
    {
        Manager.Instance.PowerUpAtkPartern(dropItem.abilityId);

        //VfxManager.instance.SpawnReceiAbiVfx(PlaneController.Instance.transform.position);
        VfxManager.instance.SpawnReceiAbiVfxTf(PlaneController.Instance.transform);

        string des = I2.Loc.LocalizationManager.GetTranslation("DropItem/PowerUp");
        UIManager.Instance.SpawnDropItemText(des);
    }
}
