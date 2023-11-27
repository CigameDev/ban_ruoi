using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VfxManager : MonoBehaviour
{
    public static VfxManager instance;

    [SerializeField] private ParticleSystem getAbilityVfx;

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

    public void PlayGetAbilityVfx(Vector3 point)
    {
        getAbilityVfx.transform.position = point;
        getAbilityVfx.Play();
    }    
}
