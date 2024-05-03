using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class VfxManager : MonoBehaviour
{
    public static VfxManager instance;

    [SerializeField] private GameObject abilityVfx;
    [SerializeField] private GameObject explosionBulletPlayerVfx;
    [SerializeField] private GameObject spineMB2Psywave;//Spine song nao
    [SerializeField] private GameObject receiAbiVfx;
    [SerializeField] private GameObject powerUpVfx;
    [SerializeField] private GameObject weldingVfx;
    [SerializeField] private GameObject fixedVfx;

    [SerializeField] private GameObject warningWave_Left;
    [SerializeField] private GameObject warningWave_Right;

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

    public void SpawnReceiAbiVfx(Vector3 position)
    {
        if(receiAbiVfx ==null)
        {
            Debug.LogError("PowerUpVfx null ");
            return;
        }    
        receiAbiVfx.Spawn(objectPool, position);
    }    

    public void SpawnReceiAbiVfxTf(Transform tf)
    {
        if (receiAbiVfx == null)
        {
            Debug.LogError("PowerUpVfx null ");
            return;
        }
        var vfx = receiAbiVfx.Spawn(tf);
        vfx.transform.localPosition = new Vector2(0, 0.5f);
    }

    public void SpawnWeldingVfx(Vector3 pos)
    {
        if(weldingVfx == null)
        {
            Debug.LogError("WeldingVfx null ");
            return ;
        }    
        weldingVfx.Spawn(objectPool,pos);
    }    
    public void SpawnFixedVfx(Vector3 pos)
    {
        if(fixedVfx == null)
        {
            Debug.LogError("FixedVfx null ");
            return;
        }    
        fixedVfx.Spawn(objectPool,pos);
    }    

    public void SpawnPowerUpVfx(Vector3 pos)
    {
        if (powerUpVfx == null)
        {
            Debug.LogError("powerUpVfx null ");
            return;
        }
        powerUpVfx.Spawn(objectPool, pos);
    }    

    public void SpawnWarningWaveLeft(Vector3 pos)
    {
        if (warningWave_Left == null)
        {
            Debug.LogError("warningWave_Left null ");
            return;
        }
        pos.x = -GameManager.Instance.GetWorldSreenXMax();
       warningWave_Left.Spawn(objectPool, pos);
    }    
    public void SpawnWarningWaveRight(Vector3 pos)
    {
        if (warningWave_Right == null)
        {
            Debug.LogError("warningWave_Right null ");
            return;
        }
        pos.x = GameManager.Instance.GetWorldSreenXMax();
        warningWave_Right.Spawn(objectPool, pos);
    }    
}
