using System;
using System.Collections;
using System.Collections.Generic;
using CogentWhir.Participle.Utilities;
using EazyEngine.Core;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using Spine;
using Spine.Unity;
using Spine.Unity.Examples;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Utils
{
    public class SpineUtils : MonoBehaviour
    {
#if UNITY_EDITOR
        public SkeletonAnimation _skeletonAnimationkeletonAnimation;

        public SkeletonAnimation SkeletonAnimation
        {
            get
            {
                if (_skeletonAnimationkeletonAnimation == null)
                {
                    _skeletonAnimationkeletonAnimation = GetComponentInChildren<SkeletonAnimation>();
                }

                return _skeletonAnimationkeletonAnimation;
            }
        }


        [Button] 
        private void ClearBoundingBox(bool del = false)
        {
            foreach (var box in FindChildObjectsByNameStartsWith(SkeletonAnimation.transform, "[BoundingBox]"))
            {
                Debug.Log($"Found {box.name}");
                if (del)
                {
                    DestroyImmediate(box.gameObject);
                }
            }
        }

        [Button]
        public void FindBox(string skinName, bool generateBox = false)
        {
            Skin skin = string.IsNullOrWhiteSpace(skinName)
                ? SkeletonAnimation.Skeleton.Data.DefaultSkin
                : SkeletonAnimation.Skeleton.Data.FindSkin(skinName);
            foreach (var s in SkeletonAnimation.Skeleton.Data.Slots)
            {
                // Debug.Log(s.Name);
                // Debug.Log(s.AttachmentName);
                Slot slot = SkeletonAnimation.Skeleton.FindSlot(s.Name);
                if (slot.Data.Name == "Shell_11" || slot.Data.BoneData.Name == "Shell_11")
                {
                    var stop = true;
                }

                if (!string.IsNullOrWhiteSpace(s.AttachmentName))
                {
                    Attachment attachment = slot != null ? skin.GetAttachment(slot.Data.Index, s.AttachmentName) : null;
                    if (attachment is BoundingBoxAttachment box)
                    {
                        Debug.Log($"Slot {s} has At bone {s.BoneData.Name} attachment {attachment.Name}");
                        if (generateBox)
                        {
                            var holder = SkeletonAnimation.transform.FindDeepChild(slot.Data.BoneData.Name);
                            Debug.Log($"Found Bone GO {holder.name}");
                            SkeletonUtility.AddBoundingBoxGameObject(null, box, slot, holder);
                            // SkeletonUtility.AddBoundingBoxGameObject(box.Name, box, slot, parent, isTrigger);
                        }
                    }
                }
            }


            // 	Slot slot = skeleton.FindSlot(slotName);
            // Attachment attachment = slot != null ? skin.GetAttachment(slot.Data.Index, attachmentName) : null;
            // if (attachment == null) {
            // 	Debug.LogFormat("Attachment in slot '{0}' named '{1}' not found in skin '{2}'.", slotName, attachmentName, skin.Name);
            // 	return null;
            // }
            //
            // BoundingBoxAttachment box = attachment as BoundingBoxAttachment;
        }

        public MonoBehaviour templateHitboxComponent;

        private void OnValidate()
        {
            if (templateHitboxComponent != null)
            {
                ((MonoBehaviour)templateHitboxComponent).enabled = false;
            }
        }

        [Button]
        private void SetupHitBoxEffect()
        {
            MonoBehaviour component = GetComponent<HitboxComponent>();
            component.enabled = false;
            if (templateHitboxComponent != null)
            {
                component = templateHitboxComponent;
            }

            if (component == null)
            {
                Debug.LogError("Need Setup template hixbox");
                return;
            }

            foreach (var box in FindChildObjectsByNameStartsWith(SkeletonAnimation.transform, "[BoundingBox]"))
            {
                Debug.Log($"Found {box.name}");
               if (box.name.ToLower().Contains("hit"))
                {
                    foreach (var c in box.gameObject.GetComponents(component.GetType()))
                    {
                        DestroyImmediate(c);
                    }

                    var newComp = box.gameObject.AddComponent(component.GetType()) as MonoBehaviour;
                    EditorUtility.CopySerialized(component, newComp);
                    newComp.enabled = true;
                }
            }
        }

        [Button]
        private void ClearHitboxComponent()
        {
            Component component = GetComponent<HitboxComponent>();
            if (templateHitboxComponent != null)
            {
                component = templateHitboxComponent;
            }

            if (component == null)
            {
                Debug.LogError("Need Setup template hixbox");
                return;
            }

            foreach (var c in SkeletonAnimation.transform.GetComponentsInChildren(component.GetType()))
            {
                Debug.Log($"Found {c.gameObject.name}");
                DestroyImmediate(c);
            }
        }

        GameObject[] FindChildObjectsByNameStartsWith(Transform parent, string nameStartsWith)
        {
            // List to store matching child objects
            List<GameObject> matchingChildren = new List<GameObject>();

            // Iterate through each child of the parent transform
            foreach (Transform child in parent)
            {
                // Check if the child's name starts with the specified string
                if (child.name.StartsWith(nameStartsWith))
                {
                    // Add the matching child to the list
                    matchingChildren.Add(child.gameObject);
                }

                // Recursively call the function for nested children
                GameObject[] nestedMatchingChildren = FindChildObjectsByNameStartsWith(child, nameStartsWith);

                // Add nested matching children to the list
                matchingChildren.AddRange(nestedMatchingChildren);
            }

            // Convert the list to an array and return it
            return matchingChildren.ToArray();
        }

#endif
    }

    [FeedbackPath("Archer/Animation Play")]
    [System.Serializable]
    public class SetAnimationSpine : MMF_Feedback
    {
        [MMFInspectorGroup("Info", true, 16)] public string animName;
        public bool isLoop;
        public float timeScale = 1f;
        public SkeletonAnimation skeletonAnimation;
        public Transform lookUpTransform;
        public bool forceCleanStart;
        public SkeletonAnimation SkeletonAnimation
        {
            get
            {
                if (skeletonAnimation == null)
                {
                    skeletonAnimation = lookUpTransform.GetComponentInChildren<SkeletonAnimation>();
                }

                return skeletonAnimation;
            }
        }

        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            var animState = SkeletonAnimation.AnimationState;
            if (forceCleanStart)
            {
                animState.SetEmptyAnimations(0);
            }
            var actionTrack = animState.SetAnimation(0, animName, isLoop);
            actionTrack.TimeScale = timeScale;

            if (forceCleanStart)
            {
                actionTrack.TrackTime = 0;
                actionTrack.MixDuration = 0;
                // SkeletonAnimation.Skeleton.SetSlotsToSetupPose();
                SkeletonAnimation.Update(0f);
                SkeletonAnimation.LateUpdate();
            }
        }
    }
    
    [FeedbackPath("Archer/ChangeSkinSpine")]
    [System.Serializable]
    public class ChangeSkinSpine : MMF_Feedback
    {
        [MMFInspectorGroup("Info", true, 16)] public string skinName;
        public SkeletonAnimation skeletonAnimation;
        public Transform lookUpTransform;

        public SkeletonAnimation SkeletonAnimation
        {
            get
            {
                if (skeletonAnimation == null)
                {
                    skeletonAnimation = lookUpTransform.GetComponentInChildren<SkeletonAnimation>();
                }

                return skeletonAnimation;
            }
        }
        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            // var animState = skeletonAnimation.Skeleton.Data;
            SkeletonAnimation.Skeleton.SetSkin(skinName);
            SkeletonAnimation.Skeleton.SetSlotsToSetupPose(); // 2. Make sure it refreshes.
            SkeletonAnimation.AnimationState.Apply(skeletonAnimation.Skeleton); 
            SkeletonAnimation.Update(0);
            SkeletonAnimation.LateUpdate();
        }
    }
    
    [FeedbackPath("Archer/ChangeSpineGhostState")]
    [System.Serializable]
    public class ChangeSpineGhostState : MMF_Feedback
    {
        [MMFInspectorGroup("Info", true, 16)] 
        public bool state;
        public SkeletonGhost skeletonGhost;
        public Transform lookUpTransform;

        public SkeletonGhost SkeletonGhost
        {
            get
            {
                if (skeletonGhost == null)
                {
                    skeletonGhost = lookUpTransform.GetComponentInChildren<SkeletonGhost>();
                }

                return skeletonGhost;
            }
        }
        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            SkeletonGhost.enabled = state;
        }
    }

    [FeedbackPath("Archer/MMF_RandomRotation")]
    [System.Serializable]
    public class MMF_RandomRotation : MMF_Feedback
    {
        [MMFInspectorGroup("Info", true, 16)] public float min;
        public float max;
        public Transform objectTransform;

        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            objectTransform.SetEulerAnglesZ(UnityEngine.Random.Range(min, max));
        }
    }

    [FeedbackPath("Archer/MMF_RotationFollowTarget")]
    [System.Serializable]
    public class MMF_RotationFollowTarget : MMF_Feedback
    {
        [MMFInspectorGroup("Info", true, 16)] public float min;
        public float max;
        public Transform objectTransform;
        public string targetTag;

        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            var target = GameObject.FindGameObjectWithTag(targetTag);
            float angleFromTwoPosition = UbhUtil.GetAngleFromTwoPosition(objectTransform, target.transform, UbhUtil.AXIS.X_AND_Y);
            objectTransform.SetEulerAnglesZ(objectTransform.position.x < 0?-90f:90f);
        }
    }

    [FeedbackPath("Archer/MMF_AddToListEnemies")]
    [System.Serializable]
    public class MMF_AddToListEnemies : MMF_Feedback
    {
        [MMFInspectorGroup("Info", true, 16)]
        public EnemyController enemyController;

        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            GenEnemy.Instance?.AddToListEnemy(enemyController);
        }
    }

    [FeedbackPath("Archer/MMF_RemoveFromListEnemies")]
    [System.Serializable]
    public class MMF_RemoveFromListEnemies : MMF_Feedback
    {
        [MMFInspectorGroup("Info", true, 16)]
        public EnemyController enemyController;

        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            GenEnemy.Instance?.RemoveFromListEnemies(enemyController);
        }
    }

    [FeedbackPath("Archer/MMF_CheckBulletExists")]
    [System.Serializable]
    public class MMF_CheckBulletExists : MMF_Feedback
    {
        [MMFInspectorGroup("Info", true, 16)]
        public ShooterBulletExists shooter;
        public UnityEvent eventPlay;

        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            if (!shooter.CheckBulletExists())
            {
                eventPlay?.Invoke();
            }
        }
    }
}