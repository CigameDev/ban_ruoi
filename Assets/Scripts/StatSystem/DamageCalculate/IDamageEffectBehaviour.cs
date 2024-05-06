using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDamageEffectBehaviour
{
    public void ResetCD(EffectDamageOverTime effect, CharacterStatComponent source, CharacterStatComponent target);
    void StopBehavior();
}
