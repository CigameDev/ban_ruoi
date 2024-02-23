using MoreMountains.Tools;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropItemGold : MonoBehaviour, IDropItemBehaviour
{
    public void ApplyItem(EffectDropItem dropItem, CharacterStatComponent target)
    {
        MMEventManager.TriggerEvent(new DropCoinValue()
        {
            coinValue = dropItem.dropItemConfig.basisAmount
        });
    }
}

[System.Serializable]

public class DropCoinValue
{
    public float coinValue;
}
