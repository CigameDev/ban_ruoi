using com.ootii.Messages;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlastWeapon : BaseWeapon, IWeapon
{
    public GameObject _ExplosionBlast;

    public float damage;

    private WeaponSettings settings;

    void Start()
    {
        SetEvents();
        settings = GameServiceManager.Instance.weaponSettings;
    }

    void OnEnable()
    {
        SetEvents();
    }

    void OnDisable()
    {
        RemoveEvents();
    }

    public void SetEvents()
    {
        MessageDispatcher.AddListener(EventsMessages.ON_ENEMY_DIE, OnEnemyDie);
    }

    public void RemoveEvents()
    {
        MessageDispatcher.RemoveListener(EventsMessages.ON_ENEMY_DIE, OnEnemyDie);
    }

    private void OnEnemyDie(IMessage rMessage)
    {
        var target = (System.Tuple<string, Transform>)rMessage.Data;
        DealDamage(target.Item2);
    }

    public void DealDamage(Transform target)
    {
        var blastObj = _ExplosionBlast.Spawn(objectPool, target.position);
        var blastEffect = blastObj.GetComponent<BlastEffect>();
        blastEffect.SetWeaponEffect(weaponEffect);
        blastEffect.SetEffectRadius(settings.blastRadius);
        var dmg = settings.blastDmgMultiply * PlaneController.Instance.outputDamage;
        blastEffect.SetPower(dmg);
        print("dmg is " + settings.blastDmgMultiply * PlaneController.Instance.outputDamage);
        /*var filter = new ContactFilter2D();
        filter.SetLayerMask(enemyLayer);
        filter.useTriggers = true;
        filter.useLayerMask = true;*/
    }

}
