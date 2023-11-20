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
    private string eventName = "Shoot";
    // Start is called before the first frame update
    public virtual void Start()
    {
        if(skeAnim != null)
        {
            listAnimations = skeAnim.skeleton.Data.Animations;
            animState = skeAnim.AnimationState;
            animState.Event += HandleAnimationStateEvent;
        }
        MessageDispatcher.AddListener(EventsMessages.ON_BOSS_TARGET_SHOOTING, OnTargetShooting);
        MessageDispatcher.AddListener(EventsMessages.ON_BOSS_PRE_SHOOTING, OnPreShooting);
        MessageDispatcher.AddListener(EventsMessages.ON_BOSS_START_SHOOTING, OnStartShooting);
        MessageDispatcher.AddListener(EventsMessages.ON_BOSS_END_SHOOTING, OnEndShooting);
        MessageDispatcher.AddListener(EventsMessages.ON_BOSS_CHANGE_PHASE, OnChangePhase);
        animState.SetAnimation(0, "Idle_11", true);
    }

    public virtual void OnDisable()
    {
        MessageDispatcher.RemoveListener(EventsMessages.ON_BOSS_TARGET_SHOOTING, OnTargetShooting);
        MessageDispatcher.RemoveListener(EventsMessages.ON_BOSS_PRE_SHOOTING, OnPreShooting);
        MessageDispatcher.RemoveListener(EventsMessages.ON_BOSS_START_SHOOTING, OnStartShooting);
        MessageDispatcher.RemoveListener(EventsMessages.ON_BOSS_END_SHOOTING, OnEndShooting);
        MessageDispatcher.RemoveListener(EventsMessages.ON_BOSS_CHANGE_PHASE, OnChangePhase);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public virtual void OnStartShooting(IMessage message)
    {
        BossAtkPartern atkPartern = (BossAtkPartern)message.Data;
        var phase = (int)atkPartern.phase;
        var id = atkPartern.id;
        var anim = listAnimations.Find(a => a.Name.Contains($"{phase + 1}{id}_Action"));
        Debug.Log($"anim.Name {anim.Name}");
        var actionTrack = animState.SetAnimation(0, anim.Name, false);
        actionTrack.End += delegate (TrackEntry entry)
        {
            MessageDispatcher.SendMessage(this, EventsMessages.ON_BOSS_END_SHOOTING, atkPartern, 0f);
        };
        animState.AddAnimation(0, $"Idle_{phase + 1}1", true, anim.Duration);
    }

    public virtual void OnPreShooting(IMessage message)
    {
        BossAtkPartern atkPartern = (BossAtkPartern)message.Data;
        var phase = (int)atkPartern.phase;
        var id = atkPartern.id;
        var anim = listAnimations.Find(a => a.Name.Contains($"{phase + 1}{id}_Pre"));
        if(anim != null)
        {
            var  preTrack = animState.SetAnimation(0, anim.Name, false);
            animState.AddAnimation(0, $"Idle_{phase + 1}1", true, anim.Duration);
            preTrack.End += delegate (TrackEntry entry)
            {
                MessageDispatcher.SendMessage(this, EventsMessages.ON_BOSS_START_SHOOTING, atkPartern, 0f);
            };
        } else
        {
            MessageDispatcher.SendMessage(this, EventsMessages.ON_BOSS_START_SHOOTING, atkPartern, 0f);
        }
    }

    public virtual void OnTargetShooting(IMessage message)
    {
        BossAtkPartern atkPartern = (BossAtkPartern)message.Data;
        var phase = (int)atkPartern.phase;
        var id = atkPartern.id;
        var anim = listAnimations.Find(a => a.Name.Contains($"{phase + 1}{id}_Target"));
        var targetTrack = animState.SetAnimation(0, anim.Name, true);
    }

    public virtual void OnEndShooting(IMessage message)
    {
        BossAtkPartern atkPartern = (BossAtkPartern)message.Data;
        var phase = (int)atkPartern.phase;
        var id = atkPartern.id;
        var anim = listAnimations.Find(a => a.Name.Contains($"{phase + 1}{id}_End"));
        
        if (anim != null)
        {
            var endTrack = animState.SetAnimation(0, anim.Name, false);
            animState.AddAnimation(0, $"Idle_{phase + 1}1", true, anim.Duration);
            endTrack.End += delegate (TrackEntry entry) {
                /*bossController.ChangeState(EnemyStates.Idle);
                bossController.BossMove();*/
            };
        } else
        {
            /*bossController.ChangeState(EnemyStates.Idle);
            bossController.BossMove();*/
            animState.AddAnimation(0, $"Idle_{phase + 1}1", true, 0f);
        }
    }

    public virtual void OnChangePhase(IMessage message)
    {
        var anim = listAnimations.Find(a => a.Name.Contains($"Level_Up"));
        var changePhaseTrack = animState.SetAnimation(0, "Level_Up", true);
        var phase = bossController.GetPhase();
        animState.AddAnimation(0, $"Idle_{(int)phase + 2}1", true, anim.Duration);
    }

    public virtual void HandleAnimationStateEvent(TrackEntry trackEntry, Spine.Event e)
    {
        Debug.Log("Event fired! " + e.Data.Name);
        bool eventMatch = string.Equals(e.Data.Name, eventName, System.StringComparison.Ordinal); // Testing recommendation: String compare.
        //bool eventMatch = (eventData == e.Data.Nam); // Performance recommendation: Match cached reference instead of string.
        if (eventMatch)
        {
            bossController.StartShot();
        }
    }
}
