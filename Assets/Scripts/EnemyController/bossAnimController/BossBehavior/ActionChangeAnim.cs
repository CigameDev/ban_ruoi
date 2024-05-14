using BehaviorDesigner.Runtime.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine;
using Spine.Unity;
using BehaviorDesigner.Runtime;

public class ActionChangeAnim : Action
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
    public string animNameNext;
    public float timeScale = 1;
    private bool isAnimFinish;

    public SharedInt phaseId;

    public override void OnAwake()
    {
        animState = SkeletonAnimation.AnimationState;
    }

    public override void OnStart()
    {
        CheckSkeletonChange();
        animState = SkeletonAnimation.AnimationState;

        if (string.IsNullOrEmpty(animName))
        {
            animState.SetAnimation(0, $"Idle_{phaseId}1", true);
            isAnimFinish = true;
            return;
        }
        var curAnimName = string.Format(animName, phaseId);
        var listAnimations = SkeletonAnimation.skeleton?.Data.Animations;
        if (listAnimations == null) return;
        var anim = listAnimations.Find(a => a.Name.Contains(curAnimName));

        if (anim == null)
        {
            animState.SetAnimation(0, $"Idle_{phaseId}1", true);
            isAnimFinish = true;
            return;
        }
        var actionTrack = animState.SetAnimation(0, curAnimName, loop);
        actionTrack.TimeScale = timeScale;
        actionTrack.End += delegate (TrackEntry trackEntry) {
            isAnimFinish = true;
        };

        if(loop)
        {
            isAnimFinish = true;
        }

        var idleAnim = listAnimations.Find(a => a.Name.Contains($"Idle_{phaseId}1"));
        if (idleAnim != null)
        {
            animState.AddAnimation(0, $"Idle_{phaseId}1", true, anim.Duration);
        }
        else if(anim == null && idleAnim == null)
        {
            animState.AddEmptyAnimation(0, 0, anim.Duration);
        }

        if (!string.IsNullOrEmpty(animNameNext))
        {
            var animNext = listAnimations.Find(a => a.Name.Contains(animNameNext));
            if(animNext != null) animState.AddAnimation(0, animNext, true, 0);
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

    private void CheckSkeletonChange()
    {
        if(skeletonAnimation != BossController.GetComponent<EnemyController>()?.skeletonAnimation)
        {
            skeletonAnimation = BossController.GetComponent<EnemyController>()?.skeletonAnimation;
        }
    }
}
