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
        AbilityItem selectCard = eventType.selectCard;
        if(selectCard.statModifiers.Count > 0)
        {
            charStatComp.AddBuff(selectCard.statModifiers);
        }
    }
}
