using System.Collections;
using System.Collections.Generic;
using DamageNumbersPro;
using MEC;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using UnityEngine;

namespace SpaceShip.Core
{
    public class MMF_Extends
    {
    }

    [System.Serializable]
    public abstract class GameAction : MMF_Feedback
    {
        public void PlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            CustomPlayFeedback(position,feedbacksIntensity);
        }
    }

    [FeedbackPath("Archer/Multi Feedback")]
    [System.Serializable]
    public class WrapMultiGameAction : GameAction
    {
        [SerializeReference]
        public List<MMF_Feedback> gameActions;
        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            foreach (var a in gameActions)
            {
                // a.PlayFeedback(position,feedbacksIntensity);
            }
        }
        
    }

    [FeedbackPath("Archer/Spawn Text")]
    [System.Serializable]
    public class SpawnTextFx : GameAction
    {
        public GameObject textDisplayPrefab;
        public string textDisplay;

        private DamageNumber DmgPrefab
        {
            get
            {
                return textDisplayPrefab.GetComponent<DamageNumber>();
            }
        }
        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            DmgPrefab.Spawn(Owner.transform.position, textDisplay);
        }
    }

    [FeedbackPath("Archer/Spawn From Pool")]
    [System.Serializable]
    public class SpawnGameObject : GameAction
    {
        [MMFInspectorGroup("Info", true, 16)] public GameObject prefab;

        public Transform parent;
        public bool isLocal;
        public Transform refScale;
        public Transform refRotation;
        public UbhBullet inheritBullet;
        public bool autoPool = false;
        public int poolSize = 5;
        public bool autoDestroy;
        [ShowIf("@autoDestroy")]
        [MinValue(0f)]
        public float destroyDelay = 0.5f;
        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            if (prefab == null)
            {
                return;
            }

            if (autoPool)
            {
                ObjectPool.PoolObjectIfNotInPool(prefab,poolSize);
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

            if (autoDestroy)
            {
                MEC.Timing.CallDelayed(destroyDelay, Segment.Update, () =>
                {
                    if (spawn.activeInHierarchy)
                    {
                        spawn.Recycle();
                    }
                });
            }
        }
        
        
    }

    [FeedbackPath("Debug/Debug Break")]
    [System.Serializable]
    public class DebugBreak : GameAction
    {
        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            Debug.Break();
        }
    }
}