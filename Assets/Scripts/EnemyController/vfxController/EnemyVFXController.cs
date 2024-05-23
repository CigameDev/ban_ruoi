using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyVFXController : MonoBehaviour
{
    public Transform enemyTransform;
    public CharacterEvents characterEvents;
    public DamageEffectManager damageEffectManager;
    public EnemyVFX_SO enemyVfxSO;
    public ObjectPool objectPool;

    private GameObject vfxRadiant;

    private GameObject vfxCorrosive;

    private GameObject vfxFrozen;

    private GameObject vfxUnfrozen;

    private GameObject vfxStatic;

    private GameObject explosionBulletPlayer;

    private void Start()
    {
        if (enemyTransform == null) enemyTransform = transform;
        if(objectPool == null)
        {
            var obj = GameObject.FindGameObjectWithTag("ObjectPool");
            objectPool = obj.GetComponent<ObjectPool>();
        }
    }

    private void OnEnable()
    {
        if (damageEffectManager != null && damageEffectManager.enabled)
        {
            /*damageEffectManager.actionOnCorrosive += OnCorrosive;
            damageEffectManager.actionEndCorrosive += EndCorrosive;
            damageEffectManager.actionOnRadiant += OnRadiant;
            damageEffectManager.actionEndRadiant += EndRadiant;
            damageEffectManager.actionOnFrozen += OnFrozen;
            damageEffectManager.actionOnUnFrozen += OnUnFrozen;
            damageEffectManager.actionOnDisarm += OnDisarm;
            damageEffectManager.actionRemoveDisarm += OnRemoveDisarm;*/
        }
        characterEvents.actionDied += DisableVFX;
        characterEvents.actionDied += OnDied;
        characterEvents.actionHitVisualized += OnHitVisualized;
        explosionBulletPlayer = Manager.Instance?.curentImpackEnemyVfx;
    }

    private void OnDisable()
    {
        if (damageEffectManager != null && damageEffectManager.enabled)
        {
            damageEffectManager.actionOnCorrosive -= OnCorrosive;
            damageEffectManager.actionEndCorrosive -= EndCorrosive;
            damageEffectManager.actionOnRadiant -= OnRadiant;
            damageEffectManager.actionEndRadiant -= EndRadiant;
            damageEffectManager.actionOnFrozen -= OnFrozen;
            damageEffectManager.actionOnUnFrozen -= OnUnFrozen;
            damageEffectManager.actionOnDisarm -= OnDisarm;
            damageEffectManager.actionRemoveDisarm -= OnRemoveDisarm;
        }
        characterEvents.actionDied -= DisableVFX;
        characterEvents.actionDied -= OnDied;
        characterEvents.actionHitVisualized -= OnHitVisualized;
        DisableVFX();
    }

    private void OnCorrosive(CharacterStatComponent source, Vector3 pos)
    {
        if(vfxCorrosive == null)
        {
            vfxCorrosive = enemyVfxSO.prefabVfxCorrosive.Spawn(enemyTransform, pos != Vector3.zero ? pos : enemyTransform.position);
        } else
        {
            vfxCorrosive.gameObject.SetActive(true);
        }
    }

    private void OnRadiant(CharacterStatComponent source, Vector3 pos)
    {
        if (vfxRadiant == null)
        {
            vfxRadiant = enemyVfxSO.prefabVfxRadiant.Spawn(enemyTransform, pos != Vector3.zero ? pos : enemyTransform.position);
        }
        else
        {
            vfxRadiant.gameObject.SetActive(true);
        }
    }

    private void OnFrozen(CharacterStatComponent source, Vector3 pos)
    {
        if (vfxFrozen == null)
        {
            if(enemyVfxSO.prefabVfxFrozen != null) vfxFrozen = enemyVfxSO.prefabVfxFrozen.Spawn(enemyTransform, pos != Vector3.zero ? pos : enemyTransform.position);
        }
        else
        {
            vfxFrozen.gameObject.SetActive(true);
        }
    }

    private void OnUnFrozen(CharacterStatComponent source)
    {
        if (vfxFrozen != null)
        { 
            vfxFrozen.gameObject.SetActive(false);
        }
        if(vfxUnfrozen == null)
        {
            if (enemyVfxSO.prefabVfxUnFrozen != null) vfxUnfrozen = enemyVfxSO.prefabVfxUnFrozen.Spawn(enemyTransform, enemyTransform.position); 
        }
    }

    private void OnDisarm(CharacterStatComponent source, Vector3 pos)
    {
        if (vfxStatic == null)
        {
            if (enemyVfxSO.prefabVfxStatic != null) vfxStatic = enemyVfxSO.prefabVfxStatic.Spawn(enemyTransform, pos != Vector3.zero? pos:enemyTransform.position);
        }
        else
        {
            vfxStatic.gameObject.SetActive(true);
        }
    }

    private void OnRemoveDisarm(CharacterStatComponent source)
    {
        if (vfxStatic != null)
        {
            vfxStatic.gameObject.SetActive(false);
        }
    }

    private void EndCorrosive(CharacterStatComponent source)
    {
        if (vfxCorrosive != null)
        {
            vfxCorrosive.gameObject.SetActive(false);
        }
    }

    private void EndRadiant(CharacterStatComponent source)
    {
        if(vfxRadiant != null){
            vfxRadiant.gameObject.SetActive(false);
        }
    }

    private void DisableVFX()
    {
        if (vfxCorrosive != null) vfxCorrosive.Recycle();
        if (vfxRadiant != null) vfxRadiant.Recycle();
        if (vfxFrozen != null) vfxFrozen.Recycle();
        if (vfxStatic != null) vfxStatic.Recycle();
        if (vfxUnfrozen != null) vfxUnfrozen.Recycle();
    }
    GameObject smallVfxExplodeBossDie;
    private void OnDied()
    {
        if (enemyVfxSO.prefabVfxExplosion != null)
        {
            smallVfxExplodeBossDie = enemyVfxSO.prefabVfxExplosion.Spawn(objectPool.transform, transform.position);
        }
    }
    public void DisableSmallVfxExplodeBossDie()
    {
        smallVfxExplodeBossDie.Recycle();
        if(enemyVfxSO.prefabVfxBigExplosionBoss != null)
        {
            enemyVfxSO.prefabVfxBigExplosionBoss.Spawn(objectPool.transform, transform.position);
        }    
    }    
    private void OnHitVisualized(Vector3 pos)
    {
        if (pos == Vector3.zero) return;
        if (explosionBulletPlayer != null) explosionBulletPlayer.Spawn(objectPool.transform, pos);
    }
}
