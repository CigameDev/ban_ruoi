using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.Tools;
public class PlaneStatComponent : CharacterStatComponent, MMEventListener<SelectCardEventData>
{
    protected override void OnEnable()
    {
        
    }

    protected override void OnDisable()
    {

    }

    public void OnMMEvent(SelectCardEventData eventType)
    {
        AbilityItem selectCard = eventType.selectCard;
        if(selectCard.statModifiers.Count > 0)
        {
            AddBuff(selectCard.statModifiers);
        }
    }
}
