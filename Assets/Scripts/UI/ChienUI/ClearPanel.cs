using AudioManager;
using SpaceShip.Audio;
using Spine;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearPanel : MonoBehaviour
{
    private SkeletonGraphic ske;

    [SpineAnimation] public string apearAnim = "Apear";
    private void Awake()
    {
        ske = GetComponent<SkeletonGraphic>();
    }
    private void OnEnable()
    {
        ske.AnimationState.ClearTrack(0);
        ske.AnimationState.SetAnimation(0, apearAnim, false).TimeScale = 1f;
        ske.AnimationState.Complete += OnAnimationComplete;
        //SoundManager.FastPlaySound(AudioConstant.CLEARWAVE_SFX);
    }
    private void OnDisable()
    {
        ske.AnimationState.Complete -= OnAnimationComplete;
    }
    private void OnAnimationComplete(TrackEntry trackEntry)
    {
        HideClear();

        //if (trackEntry.Animation.Name == "End")
        //{
        //    HideClear();
        //}
    }

    private void HideClear()
    {
        this.gameObject.SetActive(false);
    }
}
