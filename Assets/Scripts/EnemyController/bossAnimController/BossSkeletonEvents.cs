using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpineModifier", menuName = "Game02/SpineModifier", order = 200)]
public class BossSkeletonEvents : SkeletonDataModifierAsset
{
    public AnimEventModify animEventModifier;
    public List<AnimEventModifyData> listEvents;
    public override void Apply(SkeletonData skeletonData)
    {
        listEvents = animEventModifier.modifiers;
        foreach (AnimEventModifyData eventModify in listEvents) {
            var animation = skeletonData.FindAnimation(eventModify.animationName);
            Debug.Log(animation);
            Spine.EventTimeline newTimeline = new EventTimeline(eventModify.key);
            if (animation != null)
            {
                Spine.EventData eventData = new EventData(eventModify.eventName);
                eventData.Int = eventModify.key;
                Spine.Event newEvent = new Spine.Event(Mathf.Lerp(0, animation.Duration, eventModify.fireAt), eventData);
                newTimeline.SetFrame(Mathf.RoundToInt(newEvent.Time / 30), newEvent);
            }
            animation.Timelines.Add(newTimeline);
            Debug.Log(newTimeline);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
