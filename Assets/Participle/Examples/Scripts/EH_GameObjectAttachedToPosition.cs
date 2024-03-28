using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using CogentWhir.Participle;
using CogentWhir.Participle.Utilities;
using LoogLib.Utils;
using UnityEngine.Events;

namespace CogentWhir.Participle.Examples
{
    /* -----------------------------------------------------------------------------------------------------
        -- EH_GameObjectAttachedToPosition --

        This script serves as an event handler for Participle particle events.

        Causes a prefab game object to be attached to each particle in the main particle system.
        When a particle in the main system is born, the specified prefab is instantiated and
        attached to the particle. When a particle dies, the prefab game object is detached and
        destroyed. The attached prefab will track the position of the associated particle at a specified
        offset.

        Place this script on the game object that also contains the particle event dispatcher.
       ------------------------------------------------------------------------------------------------------ */

    public class EH_GameObjectAttachedToPosition : MonoBehaviour
    {
        public static Func<GameObject, GameObject> funcSupplyGO;

        public static Func<GameObject, GameObject> FuncSupplyGO
        {
            get
            {
                if (funcSupplyGO == null)
                {
                    funcSupplyGO = (go) =>
                    {
                        ObjectPool.PoolObjectIfNotInPool(go);
                        return go.Spawn();
                    };
                }

                return funcSupplyGO;
            }
        }

        public static Action<GameObject> actionReturnGO;

        public static Action<GameObject> ActionReturnGO
        {
            get
            {
                if (actionReturnGO == null)
                {
                    actionReturnGO = (go) =>
                    {
                        go.transform.localScale = Vector3.one;
                        go.Recycle();
                    };
                }

                return actionReturnGO;
            }
        }

        public string POOL_NAME => "Global";

        [Tooltip("The prefab to be attached to a particle.")]
        public GameObject prefab;

        [Tooltip("An offset from the particle at which the prefab will be attached.")]
        public Vector3 offset = Vector3.zero;

        [Tooltip("Whether or not the prefab will be kept aligned to the direction of travel.")]
        public bool alignToTravel = true;

        public bool mode2D = false;

        public System.Action<GameObject, int> OnSpawnObject;
        public System.Action<GameObject, int> OnSpawnObjectDeath;

        public bool isFixedRotation = false;
        public Vector3 fixedRotation;

        public UnityEvent<GameObject> OnNewGOSpawn;

        /* ------------------------------------------------------------------------------------------------------*/


        /*public void UpdateRotation2D(ParticleEventDispatcher.ParticleConditionalInfo eventInfo)
        {
            var gameObjects = eventInfo.dispatcher.GetAttachments(eventInfo.particleID);
            var particle = eventInfo.particles[eventInfo.index];
            foreach (var objectFollow in gameObjects)
            {
                if (isFixedRotation)
                {
                    objectFollow.transform.rotation = Quaternion.Euler(fixedRotation.x, fixedRotation.y, fixedRotation.z);
                }
                else
                {
                    var angle = Mathfs.DirToAng(particle.velocity) * Mathf.Rad2Deg;
                    if (objectFollow.transform.localScale.x < 0)
                    {
                        angle = 180 + angle;
                    }
                    objectFollow.transform.rotation = Quaternion.Euler(0, 0, angle);
                }
            }
        }*/

        public float rate = 1;
        public int trackingQuantity = 0;
        public int totalQuantity = 0;

        private void OnEnable()
        {
            trackingQuantity = 0;
            totalQuantity = 0;
        }

        /* ------------------------------------------------------------------------------------------------------
            -- Birth --

            This method will be invoked for each particle when it is born.

            Causes the follower prefab to be instantiated and attached to the particle.
           ------------------------------------------------------------------------------------------------------- */
        public void Birth(ParticleEventDispatcher.ParticleBirthInfo eventInfo)
        {
            totalQuantity++;
            if (trackingQuantity == (int)(1 / rate))
            {
                trackingQuantity = 0;
            }
            trackingQuantity++;
            if (trackingQuantity != 1)
            {
                // Debug.Log($"Tracking Birth birth {trackingQuantity}/{totalQuantity}");
                return;
            }
#if HellTap
            GameObject go = prefab.SpawnFromPool(POOL_NAME);
#else
            GameObject go = FuncSupplyGO?.Invoke(prefab);
#endif
            OnNewGOSpawn?.Invoke(go);
            OnSpawnObject?.Invoke(go, (int)eventInfo.particleID);
            // go.GetComponent<IResponseToParticle>()?.SetParticleInfo(eventInfo.dispatcher, eventInfo.particleID);
            eventInfo.dispatcher.AddPositionAttachment(eventInfo.particleID, go, offset, alignToTravel && !mode2D);
            // // Set all follower materials to be the same color as the particle.
            // Renderer[] renderers;
            // renderers = go.GetComponentsInChildren<Renderer>();
            // foreach (Renderer rend in renderers) {
            // 	rend.material.SetColor("_Color", eventInfo.particle.startColor);
            // }

            // Set all follwer particle systems to be the same color as the particle.
            // ParticleSystem[] systems;
            // systems = go.GetComponentsInChildren<ParticleSystem>();
            // ParticleSystem.MainModule partMain;
            // ParticleSystem.MinMaxGradient startColor;
            // foreach (ParticleSystem system in systems) {
            // 	partMain = system.main;
            // 	startColor = partMain.startColor;
            // 	startColor.color = eventInfo.particle.startColor;
            // 	partMain.startColor = startColor;
            // }
        }

        public void DeathBirth(ParticleEventDispatcher.ParticleDeathInfo eventInfo)
        {
#if HellTap
            GameObject go = prefab.SpawnFromPool(POOL_NAME);
#else
            GameObject go = FuncSupplyGO?.Invoke(prefab);
#endif
            // eventInfo.dispatcher.AddPositionAttachment(eventInfo.particleID, go, offset, alignToTravel && !mode2D);
            go.transform.position = eventInfo.particle.position;
            go.SetActive(true);
            OnSpawnObjectDeath?.Invoke(go, (int)eventInfo.particleID);
            // // Set all follower materials to be the same color as the particle.
            // Renderer[] renderers;
            // renderers = go.GetComponentsInChildren<Renderer>();
            // foreach (Renderer rend in renderers) {
            // 	rend.material.SetColor("_Color", eventInfo.particle.startColor);
            // }

            // Set all follwer particle systems to be the same color as the particle.
            // ParticleSystem[] systems;
            // systems = go.GetComponentsInChildren<ParticleSystem>();
            // ParticleSystem.MainModule partMain;
            // ParticleSystem.MinMaxGradient startColor;
            // foreach (ParticleSystem system in systems) {
            // 	partMain = system.main;
            // 	startColor = partMain.startColor;
            // 	startColor.color = eventInfo.particle.startColor;
            // 	partMain.startColor = startColor;
            // }
        }

        /* ------------------------------------------------------------------------------------------------------
            -- Death --

            This method will be invoked for each particle when it dies.

            Causes any follower prefabs to be destroyed.
           ------------------------------------------------------------------------------------------------------- */
        public void Death(ParticleEventDispatcher.ParticleDeathInfo eventInfo)
        {
            GameObject[] gameObjects;
            gameObjects = eventInfo.dispatcher.GetAttachments(eventInfo.particleID);
            totalQuantity--;
            if (gameObjects != null)
            {
                // Debug.Log($"Death Particle Found");
                // Debug.Log($"Death Particle Found {totalQuantity}");
                // Tell the dispatcher to stop tracking these attachments.
                eventInfo.dispatcher.RemoveAllAttachments(eventInfo.particleID);

                // Destroy the game object attachments.  
                // Alternatively, if you are using pooling, return the game objects to the pool.
                foreach (GameObject go in gameObjects)
                {
                    if (!go.activeSelf) continue;
                    if (ActionReturnGO != null)
                    {
                        ActionReturnGO.Invoke(go);
                    }
                    else
                    {
                        Destroy(go);
                    }
                }

                gameObjects = null;
            }
            else
            {
                // Debug.Log($"Death Particle Found Not");
                // Debug.Log($"Death Particle Found Not {totalQuantity}");
            }
        }

        private ParticleSystem.Particle workParticle;
        public ParticleSystem parSystem;

        public ParticleSystem ParSystem
        {
            get
            {
                if (parSystem == null)
                {
                    parSystem = GetComponent<ParticleSystem>();
                }

                return parSystem;
            }
        }

        
        public void ClearAll()
        {
            var particleEventHandle = GetComponent<ParticleEventDispatcher>();
            var attachments = particleEventHandle.GetAllAttachments();
            foreach (var attachment in attachments)
            {
                if (ActionReturnGO != null)
                {
                    ActionReturnGO.Invoke(attachment);
                }
                else
                {
                    Destroy(attachment);
                }
            }

            particleEventHandle.RemoveAllAttachments();
        }
    }

    public interface IResponseToParticle
    {
        public void SetParticleInfo(ParticleEventDispatcher dispatcher, uint particleId);
    }
}