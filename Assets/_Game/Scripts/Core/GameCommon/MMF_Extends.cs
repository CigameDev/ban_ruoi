using System;
using System.Collections;
using System.Collections.Generic;
using DamageNumbersPro;
using MEC;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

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
            CustomPlayFeedback(position, feedbacksIntensity);
        }
    }

    [FeedbackPath("Archer/Multi Feedback")]
    [System.Serializable]
    public class WrapMultiGameAction : GameAction
    {
        [SerializeReference] public List<GameAction> gameActions;

        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            foreach (var a in gameActions)
            {
                a.Owner = this.Owner;
                a.PlayFeedback(position, feedbacksIntensity);
            }
        }
    }

    [FeedbackPath("Archer/Spawn Text")]
    [System.Serializable]
    public class SpawnTextFx : GameAction
    {
        [MMFInspectorGroup("Info", true, 16)] public GameObject textDisplayPrefab;
        public string textDisplay;
        [NonSerialized] private DamageNumber _damageNumber;

        private DamageNumber DmgPrefab
        {
            get
            {
                if (_damageNumber == null)
                {
                    _damageNumber = textDisplayPrefab != null ? textDisplayPrefab.GetComponent<DamageNumber>() : null;
                }

                return _damageNumber;
            }
        }

        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            if (DmgPrefab == null)
            {
#if UNITY_EDITOR
                Debug.LogWarning(
                    "MMF Player Custom Feedback SpawnTextFx but textDisplayPrefab field null or not found DamageNumber Component.");
#endif
                return;
            }

            DmgPrefab.Spawn(Owner.transform.position, I2.Loc.LocalizationManager.GetTranslation(textDisplay));
        }
    }

    [FeedbackPath("Archer/Shake Cam")]
    [System.Serializable]
    public class ArcherShakeCam : GameAction
    {
        [MMFInspectorGroup("Info", true, 16)] public float duration = 0.1f;
        public float power = 0.1f;


        private ShakeCamera _shakeCamera;

        private ShakeCamera ShakeCamera
        {
            get
            {
                if (_shakeCamera == null)
                {
                    if (PlaneController.Instance != null)
                    {
                        _shakeCamera = PlaneController.Instance.GetComponent<ShakeCamera>();
                    }
                }

                return _shakeCamera;
            }
        }

        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            if (ShakeCamera != null)
            {
                ShakeCamera.Shake(power, duration);
            }
        }
    }

    [FeedbackPath("Archer/Spawn From Pool")]
    [System.Serializable]
    public class SpawnGameObject : GameAction
    {
        [MMFInspectorGroup("Info", true, 16)] public GameObject prefab;

        public Transform parent;
        public bool isLocal;
        public float refSizeColliderTargetRatio;
        public Transform refScale;
        public Transform refRotation;
        public UbhBullet inheritBullet;
        public bool autoPool = false;
        public int poolSize = 5;
        public bool autoDestroy;

        [ShowIf("@autoDestroy")] [MinValue(0f)]
        public float destroyDelay = 0.5f;

        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            if (prefab == null)
            {
#if UNITY_EDITOR
                Debug.LogWarning("MMF Player Custom Feedback Spawn GameObject but prefab field null.");
#endif
                return;
            }

            if (autoPool)
            {
                ObjectPool.PoolObjectIfNotInPool(prefab, poolSize);
            }

            if (isLocal && parent == null)
            {
                parent = Owner.Target != null ? Owner.Target.transform : Owner.transform;
            }

            // var prefabState = prefab.activeSelf;
            // prefab.gameObject.SetActive(false);
            var spawn = prefab.Spawn(position);
            // prefab.gameObject.SetActive(prefabState);
            if (parent != null)
            {
                spawn.transform.SetParentKeepScale(parent);
            }

            if (inheritBullet != null)
            {
                inheritBullet.OnSubBulletSpawn(spawn);
            }

            if (refSizeColliderTargetRatio != 0 && Owner != null && Owner.Target != null)
            {
                var collider = Owner.Target.GetComponentInChildren<Collider2D>();
                var size = Mathf.Min(collider.bounds.size.x, collider.bounds.size.y);
                spawn.transform.localScale = Vector3.one * size * refSizeColliderTargetRatio;
            }
            else if (refScale != null)
            {
                spawn.transform.localScale = refScale.transform.localScale;
            }

            if (refRotation != null)
            {
                spawn.transform.rotation = refRotation.transform.transform.rotation;
            }

            // spawn.gameObject.SetActive(true);

            if (autoDestroy)
            {
                MEC.Timing.CallDelayed(destroyDelay, Segment.Update, () => { spawn.Recycle(); });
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

    [FeedbackPath("Debug/Debug Draw Line")]
    [System.Serializable]
    public class DebugDrawLine : GameAction
    {
        [MMFInspectorGroup("Info", true, 16)] public Vector3 direction;
        public Color color;
        public float duration = 1f;

        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            Debug.DrawLine(position, position + direction, color, 1f);
        }
    }
}