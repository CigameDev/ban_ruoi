using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropItemPowerUp : MonoBehaviour, IDropItemBehaviour
{
    public void ApplyItem(EffectDropItem dropItem, CharacterStatComponent target)
    {
        Manager.Instance.PowerUpAtkPartern(dropItem.abilityId);
        Debug.Log($"dropItem.dropItemConfig.item.name {dropItem.dropItemConfig.item.Name}");
    }
}
