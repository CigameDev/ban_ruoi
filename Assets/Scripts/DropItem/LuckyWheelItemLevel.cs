using MoreMountains.Tools;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LuckyWheelItemLevel : MonoBehaviour, IDropItemBehaviour, MMEventListener<LevelUpNumbDecreased>
{
    private int levelUpNumb;

    public void ApplyItem(EffectDropItem dropItem, CharacterStatComponent target)
    {
        levelUpNumb = Manager.Instance.levelUpNumb;
        Debug.Log("(int)dropItem.dropItemConfig.basisAmount" + (int)dropItem.dropItemConfig.basisAmount);
        levelUpNumb += (int)dropItem.dropItemConfig.basisAmount;
        MMEventManager.TriggerEvent(new LevelUpValue()
        {
            levelUpNumb = levelUpNumb
        });
    }

    private void OnEnable()
    {
        MMEventManager.AddListener<LevelUpNumbDecreased>(this);
    }

    private void OnDisable()
    {
        MMEventManager.RemoveListener<LevelUpNumbDecreased>(this);
    }

    public void OnMMEvent(LevelUpNumbDecreased eventType)
    {
        levelUpNumb = eventType.levelUpNumb;
    }
}

[System.Serializable]

public class LevelUpValue
{
    public int levelUpNumb;
}

[System.Serializable]

public class LevelUpNumbDecreased
{
    public int levelUpNumb;
}