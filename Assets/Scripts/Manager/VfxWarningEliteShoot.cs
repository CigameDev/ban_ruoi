using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VfxWarningEliteShoot : MonoBehaviour
{
    private SkeletonAnimation ske;
    [SpineAnimation] public string vfxWarningElite;

    private void Awake()
    {
        ske = GetComponent<SkeletonAnimation>();
    }

    private void OnEnable()
    {
       if(ske == null)
        {
            Debug.LogError("Ske cua warning Elite = null");
            return;
        }

        ske.AnimationState.ClearTrack(0);
        ske.AnimationState.SetAnimation(0, vfxWarningElite, false);

        Invoke(nameof(Hide), 0.5f);
    }

    private void Hide()
    {
        this.gameObject.SetActive(false);
    }    
}
