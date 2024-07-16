using SpaceShip.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ChangeBulletMoveCtrl : MonoBehaviour
{
    public string eventName;
    [SerializeReference] public IBulletMoveCtrl newBulletMoveCtrl;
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
        if(eventName == name && Bullet.bulletMoveCtrl is BulletMovePhase)
        {
            var moveCtrl = (BulletMovePhase)Bullet.bulletMoveCtrl;
            moveCtrl.AddBulletMoveCtrl(newBulletMoveCtrl.Clone());
            moveCtrl.StartMoveByIndex(1);
        }
    }
}
