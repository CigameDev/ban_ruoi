using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDropItemBehaviour
{
    public void ApplyItem(EffectDropItem dropItem, CharacterStatComponent target);
}
