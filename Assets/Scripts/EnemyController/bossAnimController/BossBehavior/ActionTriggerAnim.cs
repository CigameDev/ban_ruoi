using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;
using BehaviorDesigner.Runtime;

public class ActionTriggerAnim : Action
{
    public BossController bossController;
    public BossController BossController
    {
        get
        {
            if (bossController == null)
            {
                bossController =this.GetComponent<BossController>();
            }

            return bossController;
        }
    }
    public SkeletonAnimation skeletonAnimation;
    
    public SkeletonAnimation SkeletonAnimation
    {
        get
        {
            if (skeletonAnimation == null)
            {
                skeletonAnimation = BossController.GetComponent<EnemyController>()?.skeletonAnimation;
            }

            return skeletonAnimation;
        }
    }
    public Spine.AnimationState animState;
    public bool loop;
    public string animName;
    public string idleAnimName = "Idle";
    public float timeScale = 1;

    private bool isAnimFinish;

    public SharedInt phaseId;

    public override void OnStart()
    {
        animState = SkeletonAnimation.AnimationState;

        var listAnimations = SkeletonAnimation.skeleton.Data.Animations;
        var anim = listAnimations.Find(a => a.Name.Contains(animName));
        if(anim != null)
        {
            var actionTrack = animState.SetAnimation(0, animName, loop);
            actionTrack.TimeScale = timeScale;
            actionTrack.End += delegate (TrackEntry trackEntry) {
                isAnimFinish = true;
            };
        } else
        {
            isAnimFinish = true;
            Debug.LogWarning("Anim not found");
        }
        
        if (loop)
        {
            isAnimFinish = true;
        }

        var idleAnim = listAnimations.Find(a => a.Name.Contains(idleAnimName));
        if (idleAnim != null)
        {
            animState.AddAnimation(0, idleAnimName, true, anim.Duration);
        } else
        {
            animState.AddEmptyAnimation(0, 0.2f, anim.Duration);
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
