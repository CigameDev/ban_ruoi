using Spine;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearPanel : MonoBehaviour
{
    private SkeletonGraphic ske;
    private void Awake()
    {
        //ske = GetComponentInChildren<SkeletonGraphic>();
        ske = GetComponent<SkeletonGraphic>();
    }
    private void OnEnable()
    {
        ske.AnimationState.SetAnimation(0, "Apear", false).TimeScale =1f;
        ske.AnimationState.AddAnimation(0, "End", false, 0.5f).TimeScale =1f;
        ske.AnimationState.Complete += OnAnimationComplete;
    }
    private void OnDisable()
    {
        ske.AnimationState.Complete -= OnAnimationComplete;
    }
    private void OnAnimationComplete(TrackEntry trackEntry)
    {
        if (trackEntry.Animation.Name == "End")
        {
            HideClear();
        }
    }

    private void HideClear()
    {
        this.gameObject.SetActive(false);
    }
}
