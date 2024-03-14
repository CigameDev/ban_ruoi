using System;
using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using SpaceShip.Core;
using UnityEngine;
using UnityEngine.Serialization;
using UnityExtensions;

public class BulletDestroyer : MonoBehaviour
{
    public LayerMask bulletLayer;
    public string bulletTag;

    public bool isDisabled;
    public bool destroyOnExit;
    public MMF_Player fbDestroyBullet;
    public bool Enable
    {
        get
        {
            return !isDisabled;
        }
        set
        {
            isDisabled = !value;
        }
    }
    protected void OnTriggerEnter2D(Collider2D c)
    {
        if (!destroyOnExit)
        {
            CheckAndDestroy(c);
        }
    }

    private void OnTriggerExit2D(Collider2D c)
    {
        if (destroyOnExit)
        {
            CheckAndDestroy(c);
        }
    }

    private void CheckAndDestroy(Collider2D c)
    {
        if(isDisabled) return;
        var isBullet = (c.tag.Equals(bulletTag));
        if (isBullet)
        {
            if(c.gameObject.TryGetComponent<IDamager>(out IDamager damager))
            {
                if (fbDestroyBullet)
                {
                    fbDestroyBullet.PlayFeedbacks(c.transform.position);
                }
                if (damager is UbhBullet ubhBullet)
                {
                    ubhBullet.Recycle(true);
                }else if (damager is DealDamageAgent dda)
                {
                    dda.Recycle(true);
                }
            }
        } 
    }
}
