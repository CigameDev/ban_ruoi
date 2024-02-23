using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    public class BulletSubpartEndLifeShooter : MonoBehaviour, IBulletSubPartCtrl
    {
        [InfoBox("This need config bullet raise attack event to work!",InfoMessageType.Warning)]
        public UnityEvent onBulletEndLife;
        public GameObject goSpawn;
        private UbhBullet _bullet;
        public bool spawnInheritScale;

        public void Init(UbhBullet bullet)
        {
            _bullet = bullet;
            bullet.OnAttack += OnBulletAttack;
        }

        private void OnDisable()
        {
            if (_bullet != null)
            {
                _bullet.OnAttack -= OnBulletAttack;
            }
            onBulletEndLife = null;
        }

        private void OnBulletAttack(Vector3 arg0)
        {
            var instance = goSpawn.Spawn();
            foreach (var shot in instance.GetComponentsInChildren<UbhBaseShot>())
            {
                // shot.damage = _bullet.Power;
                shot.SetOwner(_bullet.GetOwner());
            }
            foreach (var bullet in instance.GetComponentsInChildren<UbhBullet>())
            {
                // bullet.Power = _bullet.Power;
                bullet.SetOwner(_bullet.GetOwner());
            }

            if (spawnInheritScale)
            {
                instance.transform.localScale =  _bullet.transform.lossyScale;
            }
            onBulletEndLife?.Invoke();
            onBulletEndLife = null;
            _bullet.OnAttack -= OnBulletAttack;
            _bullet = null;
            instance.transform.position = transform.position;
        }
    }
}