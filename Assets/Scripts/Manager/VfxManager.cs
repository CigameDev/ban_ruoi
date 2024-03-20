using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VfxManager : MonoBehaviour
{
    public static VfxManager instance;

    [SerializeField] private GameObject abilityVfx;
    [SerializeField] private GameObject enemy_Explosion;
    [SerializeField] private GameObject elite_Explosion;
    [SerializeField] private GameObject champion_Explosion;
    [SerializeField] private GameObject explosionBulletPlayerVfx;
    [SerializeField] private GameObject spineMB2Psywave;//Spine song nao

    [SerializeField] private GameObject vfxCrit;
    [SerializeField] private GameObject vfxCorrosive;
    [SerializeField] private GameObject vfxRadiant;
    [SerializeField] private GameObject vfxFrozen;
    [SerializeField] private GameObject shield;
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
        var spawnPos = position + new Vector2(0f, -0.05f);
        abilityVfx.Spawn(objectPool, spawnPos);
    }    

    public void SpawnEnemyExplosion(Vector2 position)
    {
        enemy_Explosion.Spawn(objectPool, position);
    }

    public void SpawnEliteExplosion(Vector2 position)
    {
        elite_Explosion.Spawn(objectPool, position);
    }
    public void SpawnChampionExplosion(Vector2 position)
    {
        champion_Explosion.Spawn(objectPool, position);
    }

    public void SpawnExplosionBulletPlayer(Vector2 position)
    {
        explosionBulletPlayerVfx.Spawn(objectPool, position);
    }    


    public void SpawnSpineMB02Psywave(Vector2 position)
    {
        spineMB2Psywave.Spawn(objectPool, position);
    }
    public void SpawnVFXCrit(Vector3 position)
    {
        vfxCrit.Spawn(objectPool, position);
    }

    public GameObject SpawnCorrosiveVfx(Vector3 position)
    {
        return vfxCorrosive.Spawn(objectPool, position);
    }

    public GameObject SpawnRadiantVfx(Vector3 position)
    {
        return vfxRadiant.Spawn(objectPool, position);
    }

    public GameObject SpawnFrozenVfx(Vector3 position)
    {
        return vfxFrozen.Spawn(objectPool, position);
    }

    public void RecycleVfx(GameObject vfx)
    {
        if(vfx != null) vfx.Recycle();
    }

    public GameObject SpawnShield(Transform transform,Vector3 vector3)
    {
        return shield.Spawn(transform, vector3);
    }    
}
