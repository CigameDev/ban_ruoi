using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarningSpine : MonoBehaviour
{
    private SkeletonAnimation skeletonAnimation;

    private void Awake()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
    }
    private void OnEnable()
    {
        skeletonAnimation.AnimationState.SetAnimation(0, "Temp_Full", false);
        UIManager.Instance.ShakeScreen(0.02f, 3.5f);
        Invoke(nameof(HideWarning), 3.5f);
    }

    private void HideWarning()
    {
        this.gameObject.SetActive(false);
    }    
}
