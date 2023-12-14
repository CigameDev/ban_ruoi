using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarningPanel : MonoBehaviour
{
    private SkeletonGraphic ske;
    private void Awake()
    {
        ske = GetComponentInChildren<SkeletonGraphic>();
    }
    private void OnEnable()
    {
        ske.AnimationState.SetAnimation(0, "Temp_Full", false);
        UIManager.Instance.ShakeScreen(0.02f, 3.5f);
        Invoke(nameof(HideWarning), 3.5f);
    }

    private void HideWarning()
    {
        this.gameObject.SetActive(false);
    }    
}
