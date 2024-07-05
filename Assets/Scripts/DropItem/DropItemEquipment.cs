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
    public Sprite[] iconBgs;
    public string bgName = "BG_1";
    public void ApplyItem(EffectDropItem dropItem, CharacterStatComponent target)
    {
        /*MMEventManager.TriggerEvent(new DropEquipmentValue()
        {
            equipmentData = dropItem.equipmentItemData.item
        });*/
        /*GameDatabase.Instance.playerDataVariable.Value.Inventory.AddItem(dropItem.equipmentItemData.item, 1, new ItemInstance()
        {
            rarity = dropItem.equipmentItemData.rarity.ID,
            isEquip = false,
            levelItem = 1
        });*/
        var newSprite = new DictionarySprite()
        {
            state = bgName
        };
        newSprite.AddTo(ref dropItem.equipmentItemData.item.Icons);
        var bgIcon = dropItem.equipmentItemData.item.Icons.Find(t => t.state == bgName);
        switch (dropItem.equipmentItemData.rarity.ID)
        {
            case "r_common":
                bgIcon.Value = iconBgs[0];
                break;
            case "r_uncommon":
                bgIcon.Value = iconBgs[1];
                break;
            case "r_rare":
                bgIcon.Value = iconBgs[2];
                break;
            default:
                bgIcon.Value = iconBgs[0];
                break;
        }
        var reward = new ItemInventoryReward();

        reward.item = dropItem.equipmentItemData.item;
        reward.extendData = new ItemInstance()
        {
            rarity = dropItem.equipmentItemData.rarity.ID,
            isEquip = false,
            levelItem = 1
        };
        
        Manager.Instance.rewardDrop.Add(reward);
        UIManager.Instance.SpawnDropEquipment(dropItem.equipmentItemData.item.Name, dropItem.equipmentItemData.rarity.Name);
        VfxManager.instance.SpawnCoinReceiveVfx(PlaneController.Instance.transform);
        SoundManager.FastPlaySound(AudioConstant.GOLDCOLLECT_SFX);
    }
}

[System.Serializable]

public class DropEquipmentValue
{
    public CharacterEquipmentItem equipmentData;
}
