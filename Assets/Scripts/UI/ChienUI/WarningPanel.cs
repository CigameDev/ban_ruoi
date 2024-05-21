using AudioManager;
using SpaceShip.Audio;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarningPanel : MonoBehaviour
{
    private SkeletonGraphic ske;
    [SerializeField]
    [SpineAnimation] string action;
    private void Awake()
    {
        ske = GetComponentInChildren<SkeletonGraphic>();
    }
    private void OnEnable()
    {
        ske.AnimationState.ClearTrack(0);
        ske.AnimationState.SetAnimation(0, action, false);
       
        Spine.Animation animation = ske.Skeleton.Data.FindAnimation(action);
        float duration = animation.Duration;
        UIManager.Instance.ShakeScreen(0.02f, duration);
        Invoke(nameof(HideWarning), duration);
        SoundManager.FastPlaySound(AudioConstant.WARNINGBOSS_SFX);
    }

    private void HideWarning()
    {
        this.gameObject.SetActive(false);
    }


}
