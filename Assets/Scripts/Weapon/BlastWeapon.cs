using com.ootii.Messages;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlastWeapon : BaseWeapon, IWeapon
{
    public GameObject _ExplosionBlast;

    public float damage;

    void Start()
    {
        SetEvents();
    }

    void OnEnable()
    {
        SetEvents();
    }

    void OnDisable()
    {
        RemoveEvents();
    }

    public void SetWeaponEffect(WeaponEffect effect)
    {
        weaponEffect = effect;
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
        Transform target = (Transform)rMessage.Data;
        DealDamage(target);
    }

    public void DealDamage(Transform target)
    {
        var blastObj = _ExplosionBlast.Spawn(objectPool, target.position);
        var blastCollider = blastObj.GetComponent<CircleCollider2D>();
        var blastEffect = blastObj.GetComponent<BlastEffect>();
        blastEffect.SetWeaponEffect(weaponEffect);
        Collider2D[] enemies = new Collider2D[] { };
        var filter = new ContactFilter2D();
        filter.SetLayerMask(enemyLayer);
        filter.useTriggers = true;
        filter.useLayerMask = true;
       /* int countEnemies = Physics2D.OverlapCollider(blastCollider, filter, enemies);
        Debug.Log($"countEnemies {countEnemies}");
        if (countEnemies > 0)
        {
            
            foreach(Collider2D enemy in enemies)
            {
                if (enemy.tag.Equals("Enemy"))
                {
                    var enemyController = enemy.GetComponent<EnemyController>();
                    enemyController.TakeEffect(weaponEffect);
                }
            }
        }*/
    }

    public void UpdatePool(Transform pool)
    {
        objectPool = pool;
    }
}
