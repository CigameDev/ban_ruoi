using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RunAnimationEnd : Action
{
    public BossController bossController;
    public SkeletonAnimation skeletonAnimation;
    public Spine.AnimationState animState;
    public string animName;
    public float offTime;
    public SharedFloat cdTimer;
    private bool isAnimFinish;
    public SharedBool isShooting;
    public SharedBool canAtk;
    public SharedBool canMove;
    public SharedInt phaseId;

    public override void OnAwake()
    {

    }

    public override void OnStart()
    {
        animState = skeletonAnimation.AnimationState;
        var listAnimations = skeletonAnimation.skeleton.Data.Animations;
        if (string.IsNullOrEmpty(animName))
        {
            isAnimFinish = true;
            return;
        }
        var anim = listAnimations.Find(a => a.Name.Contains(animName));
        
        var actionTrack = animState.SetAnimation(0, animName, false);
        actionTrack.End += delegate (TrackEntry trackEntry) {
            isAnimFinish = true;
        };
        animState.AddAnimation(0, $"Idle_{phaseId}1", true, anim.Duration);
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        if (string.IsNullOrEmpty(animName) || isAnimFinish)
        {
            isAnimFinish = false;
            isShooting.SetValue(false);
            canAtk.SetValue(false);
            canMove.SetValue(true);
            cdTimer.SetValue(offTime);
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }
}
