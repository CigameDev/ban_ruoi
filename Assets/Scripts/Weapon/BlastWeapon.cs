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

    private int count;

    private float cooldown = 0.3f;

    private bool canBlast = true;

    private CharacterStatComponent planeStatComp;

    void Start()
    {
        SetEvents();
        settings = GameServiceManager.Instance.weaponSettings;
        planeStatComp = PlaneController.Instance.GetComponent<CharacterStatComponent>(); // apply stat damage base and multiply
        UpdateBaseStats(planeStatComp);
        weaponStats.RemoveAllBuff();
        weaponStats.AddBuff(settings.blastStatModifiers);

    }

    void OnEnable()
    {
        SetEvents();
    }

    void OnDisable()
    {
        RemoveEvents();
    }

    void OnDestroy()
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
        StartCoroutine(DealDamage(target.Item2));
    }

    public IEnumerator DealDamage(Transform target)
    {
        if (!canBlast) yield break;
        canBlast = false;
        var blastObj = _ExplosionBlast.Spawn(objectPool, target.position);
        var blastEffect = blastObj.GetComponent<BlastEffect>();
        blastEffect.SetWeaponEffect(weaponEffect);
        blastEffect.SetEffectRadius(settings.blastRadius);
        
        var dmg = weaponStats.GetStatValue(StatType.damage);

        blastEffect.SetPower(dmg);
        blastEffect.SetOwner(planeStatComp);
        blastEffect.SetWeaponStats(weaponStats);
        yield return new WaitForSeconds(cooldown);
        canBlast = true;
        //blastEffect.DealDamage(settings.blastRadius);
        /*var filter = new ContactFilter2D();
        filter.SetLayerMask(enemyLayer);
        filter.useTriggers = true;
        filter.useLayerMask = true;*/
    }

    void IWeapon.DealDamage(Transform target)
    {
        throw new NotImplementedException();
    }
}
