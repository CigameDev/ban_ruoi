using com.ootii.Messages;
using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss1AnimController : MonoBehaviour
{
    public BossController bossController;
    public SkeletonAnimation skeAnim;
    public Spine.AnimationState animState;
    public Spine.ExposedList<Spine.Animation> listAnimations;

    // Start is called before the first frame update
    void Start()
    {
        if(skeAnim != null)
        {
            listAnimations = skeAnim.skeleton.Data.Animations;
            animState = skeAnim.AnimationState;
            animState.Event += HandleAnimationStateEvent;
        }
        MessageDispatcher.AddListener(EventsMessages.ON_BOSS_PRE_SHOOTING, OnPreShooting);
        MessageDispatcher.AddListener(EventsMessages.ON_BOSS_START_SHOOTING, OnStartShooting);
        MessageDispatcher.AddListener(EventsMessages.ON_BOSS_END_SHOOTING, OnEndShooting);
    }

    private void OnDisable()
    {
        MessageDispatcher.RemoveListener(EventsMessages.ON_BOSS_PRE_SHOOTING, OnPreShooting);
        MessageDispatcher.RemoveListener(EventsMessages.ON_BOSS_START_SHOOTING, OnStartShooting);
        MessageDispatcher.RemoveListener(EventsMessages.ON_BOSS_END_SHOOTING, OnEndShooting);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PreScreamFinish()
    {
        bossController.bossAnimator.SetTrigger("skill_2_1_action");
    }

    public void PreSonicWaveFinish()
    {
        bossController.bossAnimator.SetTrigger("skill_1_1_action");
        bossController.StartShot();
    }

    private void OnStartShooting(IMessage message)
    {
        BossAtkPartern atkPartern = (BossAtkPartern)message.Data;
        var phase = (int)atkPartern.phase;
        var id = atkPartern.id;
        var anim = listAnimations.Find(a => a.Name.Contains($"{phase + 1}{id}"));
        animState.SetAnimation(0, anim.Name, false);
    }

    private void OnPreShooting(IMessage message)
    {
        BossAtkPartern atkPartern = (BossAtkPartern)message.Data;
    }

    private void OnEndShooting(IMessage message)
    {
        BossAtkPartern atkPartern = (BossAtkPartern)message.Data;
    }

    private void HandleAnimationStateEvent(TrackEntry trackEntry, Spine.Event e)
    {
        Debug.Log("Event fired! " + e.Data.Name);
        /*//bool eventMatch = string.Equals(e.Data.Name, eventName, System.StringComparison.Ordinal); // Testing recommendation: String compare.
        bool eventMatch = (eventData == e.Data); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch)
        {
            Play();
        }*/
    }
}
