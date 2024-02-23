using MoreMountains.Tools;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DropItemReceiver : ReceiveEffect, MMEventListener<LootItem>
{
    private void OnEnable()
    {
        MMEventManager.AddListener<LootItem>(this);
    }

    private void OnDisable()
    {
        MMEventManager.RemoveListener<LootItem>(this);
    }

    public void OnMMEvent(LootItem eventType)
    {
        Debug.LogError("event");
        var itemDrop = eventType.item.GetComponent<ItemDrop>();
        if (itemDrop == null) return;
        EffectItem effect = itemDrop.item;
        LoadTargetComp();
        bool isStack = false;
        foreach (var effExists in effectInstances)
        {
            if (effExists.effectItem == effect)
            {
                isStack = effExists.effectController.DoStack(effExists);
            }

            if (isStack)
            {
                effExists.effectController.ApplyEffectData(target);
                eventType.item.Recycle();
                return;
            }
        }
        var newEffectInstance = new EffectInstance()
        {
            effectController = effect.effectController.Clone(),
            effectItem = effect
        };
        var dropItemController = (EffectDropItem)newEffectInstance.effectController;
        dropItemController.dropItemConfig = itemDrop.dropItemConfig;
        effectInstances.Add(newEffectInstance);
        effectInstances[^1].effectController.InitEffect(this, effect);
        effectInstances[^1].effectController.ApplyEffectData(target);
        
        eventType.item.Recycle();
    }
}
