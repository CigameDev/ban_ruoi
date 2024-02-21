using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VfxWarningEliteShoot : MonoBehaviour
{
    private SkeletonAnimation ske;
    [SpineAnimation] public string vfxWarningElite;
    [SpineAnimation] public string vfxPreAttack;
    [SpineAnimation] public string vfxLoop;

    [HideInInspector] public TrackEntry trackEntry;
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
        //ske.AnimationState.SetAnimation(0, vfxWarningElite, false).TimeScale = 1f;//0.5
        //ske.AnimationState.AddAnimation(0, vfxPreAttack, false, 0).TimeScale = 0.5f;//0.26
        //ske.AnimationState.AddAnimation(0, vfxLoop, true, 0).TimeScale = 0.5f;

    }

    public void SetAnimation(string nameAnim,float timeScale,bool isLoop)
    {
        ske.AnimationState.ClearTrack(0);
        trackEntry = ske.AnimationState.SetAnimation(0,nameAnim,isLoop);
        trackEntry.TimeScale = timeScale;
        //ske.AnimationState.SetAnimation(0,nameAnim,false).TimeScale = timeScale;
    }    

    public  bool IsSuccessTrackEntry()
    {
        if(trackEntry == null)return false;
        return trackEntry.IsComplete;
    }    
}
