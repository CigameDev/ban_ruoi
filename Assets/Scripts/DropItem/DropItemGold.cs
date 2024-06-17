using AudioManager;
using MoreMountains.Tools;
using SpaceShip.Audio;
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
        VfxManager.instance.SpawnCoinReceiveVfx(PlaneController.Instance.transform);
        SoundManager.FastPlaySound(AudioConstant.GOLDCOLLECT_SFX);
    }
}

[System.Serializable]

public class DropCoinValue
{
    public float coinValue;
}
