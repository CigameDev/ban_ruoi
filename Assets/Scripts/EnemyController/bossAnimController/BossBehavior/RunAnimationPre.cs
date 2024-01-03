using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;
using BehaviorDesigner.Runtime;

public class RunAnimationPre : Action
{
    public BossController bossController;
    public SkeletonAnimation skeletonAnimation;

    public SkeletonAnimation SkeletonAnimation
    {
        get
        {
            if (skeletonAnimation == null)
            {
                skeletonAnimation = bossController?.GetComponent<EnemyController>()?.skeletonAnimation;
            }

            return skeletonAnimation;
        }
    }
    public Spine.AnimationState animState;

    public bool isTarget;
    
    public string animName;

    public float timeScale = 1;

    private bool isAnimFinish;

    public SharedInt phaseId;

    public override void OnAwake()
    {
        if (bossController == null)
        {
            bossController = GetComponent<BossController>();
        }
    }

    public override void OnStart()
    {
        animState = SkeletonAnimation.AnimationState;

        if (string.IsNullOrEmpty(animName))
        {
            isAnimFinish = true;
            return;
        }
        var listAnimations = SkeletonAnimation.skeleton.Data.Animations;
        var anim = listAnimations.Find(a => a.Name.Contains(animName));

        if(anim == null)
        {
            isAnimFinish = true;
            return;
        }
        var preTrack = animState.SetAnimation(0, animName, isTarget);
        preTrack.TimeScale = timeScale;
        if (isTarget)
        {
            isAnimFinish = true;
            return;
        }
        preTrack.End += delegate (TrackEntry trackEntry) {
            isAnimFinish = true;
        };
        var idleAnim = listAnimations.Find(a => a.Name.Contains($"Idle_{phaseId}1"));
        if (idleAnim != null)
        {
            animState.AddAnimation(0, $"Idle_{phaseId}1", true, anim.Duration);
        } else
        {
            animState.AddEmptyAnimation(preTrack.TrackIndex, 0.2f, anim.Duration);
        }
        
        
    }

    // Update is called once per frame
    public override TaskStatus OnUpdate()
    {
        if (string.IsNullOrEmpty(animName) || isAnimFinish)
        {
            isAnimFinish = false;
            return TaskStatus.Success;
        }
        return TaskStatus.Running;
    }
}
