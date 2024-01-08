using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VfxManager : MonoBehaviour
{
    public static VfxManager instance;

    [SerializeField] private GameObject abilityVfx;
    [SerializeField] private GameObject explosionVfx;
    [SerializeField] private GameObject explosionBulletPlayerVfx;
    [SerializeField] private GameObject spineMB2Psywave;//Spine song nao


    [SerializeField] Transform objectPool;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }    
    }

   public void SpawnAbilityVfx(Vector2 position)
    {
        abilityVfx.Spawn(objectPool, position);
    }    

    public void SpawnExplosionVfx(Vector2 position)
    {
        explosionVfx.Spawn(objectPool, position);
    }

    public void SpawnExplosionBulletPlayer(Vector2 position)
    {
        explosionBulletPlayerVfx.Spawn(objectPool, position);
    }    


    public void SpawnSpineMB02Psywave(Vector2 position)
    {
        spineMB2Psywave.Spawn(objectPool, position);
    }
}
