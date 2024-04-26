using MoreMountains.Feedbacks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBulletStopMove : MonoBehaviour
{
    [SerializeField] private HealthManager healthManager;
    [SerializeField] private UbhBullet bullet;
    [SerializeField] private MMF_Player fbDeath;
    private bool isDie;

    private void OnEnable()
    {
        isDie = false;
        if (healthManager != null)
        {
            healthManager.died += EnemyDie;
        }
    }

    void OnDisable()
    {
        if (healthManager != null)
        {
            healthManager.died -= EnemyDie;
        }
    }

    void EnemyDie(HealthManager health)
    {
        if (isDie) return;
        isDie = true;
        bullet.StopMove();
        if (fbDeath != null) fbDeath?.PlayFeedbacks();
    }
}
