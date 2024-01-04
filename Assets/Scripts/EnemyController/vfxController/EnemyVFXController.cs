using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyVFXController : MonoBehaviour
{
    public Transform enemyTransform;
    public CharacterEvents characterEvents;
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
        characterEvents.actionOnCorrosive += OnCorrosive;
        characterEvents.actionOnRadiant += OnRadiant;
        characterEvents.actionOnFrozen += OnFrozen;
        characterEvents.actionOnUnFrozen += OnUnFrozen;
        characterEvents.actionDied += DisableVFX;
    }

    private void OnDisable()
    {
        characterEvents.actionOnCorrosive -= OnCorrosive;
        characterEvents.actionOnRadiant -= OnRadiant;
        characterEvents.actionOnFrozen -= OnFrozen;
        characterEvents.actionOnUnFrozen -= OnUnFrozen;
        characterEvents.actionDied -= DisableVFX;
        DisableVFX();
    }

    private void OnCorrosive()
    {
        if(vfxCorrosive == null)
        {
            vfxCorrosive = enemyVfxSO.prefabVfxCorrosive.Spawn(enemyTransform, enemyTransform.position);
        } else
        {
            vfxCorrosive.gameObject.SetActive(true);
        }
    }

    private void OnRadiant()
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

    private void OnFrozen()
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

    private void OnUnFrozen()
    {
        if (vfxFrozen != null)
        { 
            vfxFrozen.gameObject.SetActive(false);
        }
    }

    private void DisableVFX()
    {
        if(vfxCorrosive != null) vfxCorrosive.gameObject.SetActive(false);
        if (vfxRadiant != null) vfxRadiant.gameObject.SetActive(false);
        if (vfxFrozen != null) vfxFrozen.gameObject.SetActive(false);
    }
}
