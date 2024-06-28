using com.ootii.Messages;
using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LuckyWheelReceiver : ReceiveEffect
{
    private void OnEnable()
    {
        MessageDispatcher.AddListener(EventsMessages.LUCKY_WHEEL_CLAIM_REWARD, OnLuckyWheelClaim);
    }

    private void OnDisable()
    {
        MessageDispatcher.RemoveListener(EventsMessages.LUCKY_WHEEL_CLAIM_REWARD, OnLuckyWheelClaim);
    }

    private void OnLuckyWheelClaim(IMessage message)
    {
        var listRewardItems = (List<RewardItem>)message.Data;
        foreach (RewardItem rewardItem in listRewardItems)
        {
            ReceiRewardItem(rewardItem);
        }
    }

    private void ReceiRewardItem(RewardItem rewardItem)
    {
        LoadTargetComp();
        bool isStack = false;
        var effect = rewardItem.itemConfig.item;
        foreach (var effExists in effectInstances)
        {
            if (effExists.effectItem == effect)
            {
                isStack = effExists.effectController.DoStack(effExists,null,target);
            }

            if (isStack)
            {
                var dropItemExistsController = (EffectDropItem)effExists.effectController;
                dropItemExistsController.dropItemConfig = rewardItem.itemConfig;
                effExists.effectController.ApplyEffectData(target);
                return;
            }
        }
        var newEffectInstance = new EffectInstance()
        {
            effectController = effect.effectController.Clone(),
            effectItem = effect
        };
        var dropItemController = (EffectDropItem)newEffectInstance.effectController;
        dropItemController.dropItemConfig = rewardItem.itemConfig;
        effectInstances.Add(newEffectInstance);
        effectInstances[^1].effectController.InitEffect(this, effect);
        effectInstances[^1].effectController.ApplyEffectData(target);
    }
}
