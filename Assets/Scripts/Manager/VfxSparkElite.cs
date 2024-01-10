using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VfxSparkElite : MonoBehaviour
{
    private SkeletonAnimation skeAnim;
    private Spine.AnimationState skeState;
    [SpineAnimation] public string sparkElite;

    private void Awake()
    {
        skeAnim = GetComponent<SkeletonAnimation>();
        skeState = skeAnim.AnimationState;
    }

    private void OnEnable()
    {
        skeState.ClearTrack(0);
        var trackEntry = skeState.SetAnimation(0, sparkElite, false);
        trackEntry.TimeScale = 2f;
        trackEntry.Complete += VfxSparkElite_Complete;
    }

    private void VfxSparkElite_Complete(Spine.TrackEntry trackEntry)
    {
        this.gameObject.SetActive(false);
    }
}
