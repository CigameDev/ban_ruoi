using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
    public class BulletSubpartEndLifeShooter : MonoBehaviour, IBulletSubPartCtrl
    {
        public UnityEvent onBulletEndLife;
        public GameObject goSpawn;
        private UbhBullet _bullet;
        public bool spawnInheritScale;

        public void Init(UbhBullet bullet)
        {
            _bullet = bullet;
            bullet.OnAttack += OnBulletEndLife;
        }

        private void OnDisable()
        {
            if (_bullet != null)
            {
                _bullet.OnAttack -= OnBulletEndLife;
            }
            onBulletEndLife = null;
        }

        private void OnBulletEndLife()
        {
            var instance = goSpawn.Spawn();
            foreach (var shot in goSpawn.GetComponentsInChildren<UbhBaseShot>())
            {
                // shot.damage = _bullet.Power;
                shot.SetOwner(_bullet.GetOwner());
            }
            foreach (var bullet in goSpawn.GetComponentsInChildren<UbhBullet>())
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
            _bullet.OnAttack -= OnBulletEndLife;
            _bullet = null;
            instance.transform.position = transform.position;
        }
    }
}