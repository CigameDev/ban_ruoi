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
    public int bulletDamage = 9999; //should destroy all bullet, except is no life and damage over time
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
                UbhBullet bullet = null;
                if (damager is UbhBullet ubhBullet)
                {
                    bullet = ubhBullet;
                }else if (damager is DealDamageAgent dda)
                {
                    bullet = dda.bullet;
                }

                if (bullet != null && bullet.IsCanDestroyByEffect())
                {
                    var pos = bullet.transform.position;
                    if (bullet.IsCanDestroyByEffect())
                    {
                        if (fbDestroyBullet)
                        {
                            fbDestroyBullet.Target = bullet.gameObject;
                            fbDestroyBullet.PlayFeedbacks(pos);
                        }

                        bullet.DeductLife(bulletDamage);
                    }
                }
            }
        } 
    }
}
