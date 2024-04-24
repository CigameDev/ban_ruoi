using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBulletStopMove : MonoBehaviour
{
    [SerializeField] private HealthManager healthManager;
    [SerializeField] private UbhBullet bullet;

    private void OnEnable()
    {
        if (healthManager != null)
        {
            healthManager.died += EnemyDie;
        }
    }

    // Update is called once per frame
    void OnDisable()
    {
        if (healthManager != null)
        {
            healthManager.died -= EnemyDie;
        }
    }

    void EnemyDie(HealthManager health)
    {
        bullet.StopMove();
    }
}
