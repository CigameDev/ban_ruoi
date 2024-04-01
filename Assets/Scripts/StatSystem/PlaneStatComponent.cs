using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.Tools;
public class PlaneStatComponent : MonoBehaviour, MMEventListener<SelectCardEventData>
{
    public CharacterStatComponent charStatComp;
    private void OnEnable()
    {
        MMEventManager.AddListener(this);
    }

    private void OnDisable()
    {
        MMEventManager.RemoveListener(this);
    }

    public void OnMMEvent(SelectCardEventData eventType)
    {
        var selectCard = eventType.selectCard;
        if (selectCard is AbilityItem abilityItem)
        {
            if (abilityItem.statModifiers.Count > 0)
            {
                //charStatComp.AddBuff(abilityItem.statModifiers);
            }
        }
    }
}
