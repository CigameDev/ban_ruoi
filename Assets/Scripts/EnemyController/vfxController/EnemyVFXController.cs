using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyVFXController : MonoBehaviour
{
    public Transform enemyTransform;
    public CharacterEvents characterEvents;
    public DamageEffectManager damageEffectManager;
    public EnemyVFX_SO enemyVfxSO;

    private GameObject vfxRadiant;

    private GameObject vfxCorrosive;

    private GameObject vfxFrozen;

    private void Start()
    {
        if (enemyTransform == null) enemyTransform = transform;
    }

    private void OnEnable()
    {
        damageEffectManager.actionOnCorrosive += OnCorrosive;
        damageEffectManager.actionEndCorrosive += EndCorrosive;
        damageEffectManager.actionOnRadiant += OnRadiant;
        damageEffectManager.actionEndRadiant += EndRadiant;
        damageEffectManager.actionOnFrozen += OnFrozen;
        damageEffectManager.actionOnUnFrozen += OnUnFrozen;
        characterEvents.actionDied += DisableVFX;
    }

    private void OnDisable()
    {
        damageEffectManager.actionOnCorrosive -= OnCorrosive;
        damageEffectManager.actionEndCorrosive -= EndCorrosive;
        damageEffectManager.actionOnRadiant -= OnRadiant;
        damageEffectManager.actionEndRadiant -= EndRadiant;
        damageEffectManager.actionOnFrozen -= OnFrozen;
        damageEffectManager.actionOnUnFrozen -= OnUnFrozen;
        characterEvents.actionDied -= DisableVFX;
        DisableVFX();
    }

    private void OnCorrosive(CharacterStatComponent source)
    {
        if(vfxCorrosive == null)
        {
            vfxCorrosive = enemyVfxSO.prefabVfxCorrosive.Spawn(enemyTransform, enemyTransform.position);
        } else
        {
            vfxCorrosive.gameObject.SetActive(true);
        }
    }

    private void OnRadiant(CharacterStatComponent source)
    {
        if (vfxRadiant == null)
        {
            vfxRadiant = enemyVfxSO.prefabVfxRadiant.Spawn(enemyTransform, enemyTransform.position);
        }
        else
        {
            vfxRadiant.gameObject.SetActive(true);
        }
    }

    private void OnFrozen(CharacterStatComponent source)
    {
        if (vfxFrozen == null)
        {
            vfxFrozen = enemyVfxSO.prefabVfxFrozen.Spawn(enemyTransform, enemyTransform.position);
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
        if(vfxCorrosive != null) vfxCorrosive.gameObject.SetActive(false);
        if (vfxRadiant != null) vfxRadiant.gameObject.SetActive(false);
        if (vfxFrozen != null) vfxFrozen.gameObject.SetActive(false);
    }
}
