using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ChangeBulletMoveCtrl : MonoBehaviour
{
    public string eventName;
    [SerializeReference] public IBulletMoveCtrl newBulletMoveCtrl;
    public StatSOListKeyValue options;
    public string bulletSpeedOptionKey;
    private UbhBullet ubhBullet;
    public UbhBullet Bullet
    {
        get
        {
            if (ubhBullet == null)
            {
                ubhBullet = GetComponent<UbhBullet>();
            }

            return ubhBullet;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void OnEnable()
    {
        Bullet.bulletCustomEvent += ChangeBulletMoveEvent;
    }

    private void OnDisable()
    {
        Bullet.bulletCustomEvent -= ChangeBulletMoveEvent;
    }

    private void ChangeBulletMoveEvent(string name)
    {
        if(newBulletMoveCtrl is BulletMoveToTargetMotion)
        {
            BulletMoveToTargetMotion bulletMoveCtrl = (BulletMoveToTargetMotion)newBulletMoveCtrl;
            bulletMoveCtrl.speed = options.GetFloatValue(bulletSpeedOptionKey);
            newBulletMoveCtrl = bulletMoveCtrl;
        }
        
        if (eventName == name && Bullet.bulletMoveCtrl is BulletMovePhase)
        {
            var moveCtrl = (BulletMovePhase)Bullet.bulletMoveCtrl;
            moveCtrl.AddBulletMoveCtrl(newBulletMoveCtrl.Clone());
            moveCtrl.StartMoveByIndex(1);
        }
    }
}
