using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlastEffect : BaseWeaponEffect
{
    public CircleCollider2D effectCollider;

    public ParticleSystem effectParticle;

    public void SetEffectRadius(float radius)
    {
        var ratio = radius / effectCollider.radius;
        effectCollider.radius = radius;
        var main = effectParticle.main;
        main.startSizeMultiplier = ratio;
    }
}
