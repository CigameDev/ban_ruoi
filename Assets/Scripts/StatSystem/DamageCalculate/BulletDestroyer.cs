using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletDestroyer : MonoBehaviour
{
    public LayerMask bulletLayer;
    public string bulletTag;

    protected void OnTriggerEnter2D(Collider2D c)
    {
        var isBullet = (c.tag.Equals(bulletTag));
        if (isBullet)
        {
            if(c.gameObject.TryGetComponent(out UbhBullet bullet))
            {
                bullet.Recycle();
            }
        } 
    }
}
