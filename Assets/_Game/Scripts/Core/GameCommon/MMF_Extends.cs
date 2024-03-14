using System.Collections;
using System.Collections.Generic;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace SpaceShip.Core
{
    public class MMF_Extends
    {
    }


    [FeedbackPath("Archer/Spawn From Pool")]
    [System.Serializable]
    public class SpawnGameObject : MMF_Feedback
    {
        [MMFInspectorGroup("Info", true, 16)] public GameObject prefab;

        public Transform parent;
        public bool isLocal;
        public Transform refScale;
        public Transform refRotation;
        public UbhBullet inheritBullet;
        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            if (prefab == null)
            {
                return;
            }

            if (isLocal && parent == null)
            {
                parent = Owner.transform;
            }
            var spawn = prefab.Spawn(parent, position);
            if (inheritBullet != null)
            {
                inheritBullet.OnSubBulletSpawn(spawn);
            }
            if (refScale != null)
            {
                spawn.transform.localScale = refScale.transform.localScale;
            }

            if (refRotation != null)
            {
                spawn.transform.rotation = refRotation.transform.transform.rotation;
            }
        }
        
        
    }

    [FeedbackPath("Debug/Debug Break")]
    [System.Serializable]
    public class DebugBreak : MMF_Feedback
    {
        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            Debug.Break();
        }
    }
}