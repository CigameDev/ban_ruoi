using AudioManager;
using MoreMountains.Tools;
using SpaceShip.Audio;
using SpaceShip.Core;
using SpaceShip.Equipment;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropItemEquipment : MonoBehaviour, IDropItemBehaviour
{
    public void ApplyItem(EffectDropItem dropItem, CharacterStatComponent target)
    {
        /*MMEventManager.TriggerEvent(new DropEquipmentValue()
        {
            equipmentData = dropItem.equipmentItemData.item
        });*/
        GameDatabase.Instance.playerDataVariable.Value.Inventory.AddItem(dropItem.equipmentItemData.item, 1, new ItemInstance()
        {
            rarity = dropItem.equipmentItemData.rarity.ID,
            isEquip = false,
            levelItem = 1
        });
        var reward = new ItemInventoryReward();
        reward.item = dropItem.equipmentItemData.item;
        Manager.Instance.rewardDrop.Add(reward);
        UIManager.Instance.SpawnDropEquipment(dropItem.equipmentItemData.item.name, dropItem.equipmentItemData.rarity.name);
        VfxManager.instance.SpawnCoinReceiveVfx(PlaneController.Instance.transform);
        SoundManager.FastPlaySound(AudioConstant.GOLDCOLLECT_SFX);
    }
}

[System.Serializable]

public class DropEquipmentValue
{
    public CharacterEquipmentItem equipmentData;
}
