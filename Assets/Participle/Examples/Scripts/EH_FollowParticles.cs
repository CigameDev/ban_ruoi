using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using CogentWhir.Participle;
using CogentWhir.Participle.Utilities;

namespace CogentWhir.Participle.Examples {

    /* -----------------------------------------------------------------------------------------------------
		-- EH_FollowParticles --
		
		This script serves as an event handler for Participle particle events.

		Provides the ability for the particles of particle system A (the main particle system) to be 
		followed by one or more particles emitted from particle system B (the follower particle system).
        Each time a particle in system A is born, one or more particles from system B are emitted to follow
        it.

		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

    public class EH_FollowParticles : MonoBehaviour {

        [Tooltip("The minimum number of followers for each particle.")]
        public int minFollowers = 1;

        [Tooltip("The maximum number of followers for each particle.")]
        public int maxFollowers = 1;

        [Tooltip("The minimum follow distance.")]
        public float minDistance = 1;

        [Tooltip("The maximum follow distance.")]
        public float maxDistance = 1;

        [Tooltip("Smoothness of follow motion. Larger values are smoother. Zero turns off smoothing.")]
        public float smoothing = 1;

        [Tooltip("The particle system from which follow particles will be emitted.")]
        public ParticleSystem followers;

        /* ------------------------------------------------------------------------------------------------------*/

        // Data we will store on a per particle basis using the particle event dispatcher.
        // This data is stored on the followed (system A) particles.
        private class FollowedData : ParticleInfoClientData {
            public Vector3 velocity;
            public Vector3 position;
            public float remainingLifetime;
        }

        // Data we will store on a per particle basis using the particle event dispatcher.
        // This data is stored on the follower (system B) particles.
        private class FollowerData : ParticleInfoClientData {

            public uint targetParticleID;
            public float followDistance;

        }

        // Data for the pending particles queue. 
        private struct PendingParticleData {

            public uint particleID;
            public float followerDistance;
        }

        // A list of particles that have been born but haven't had a follower assigned yet.
        // When a follower particle is born it will grab the particle at the head of the queue
        // and start following it.
        // We need this list to communicate data between the followed and the follower particles. 
        private Queue<PendingParticleData> pendingParticlesToFollow;

        // The dispatcher for followed particles (system A).
        private ParticleEventDispatcher followedDispatcher;

        // Interpreted smoothing value.
        private float actualSmoothing;

        private FollowedData workFollowedData;
        private FollowerData workFollowerData;
        private ParticleSystem.Particle workParticle;
        private PendingParticleData workPendingParticleData;
        private Vector3 workPosition;

        private ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams();

        public void Awake() {
            followedDispatcher = GetComponent<ParticleEventDispatcher>();

            smoothing = Mathf.Abs(smoothing);
            if (smoothing > 0) {
                actualSmoothing = 1.0f / smoothing;
            } else {
                actualSmoothing = float.MaxValue;
            }

        }

        public void Start() {
            pendingParticlesToFollow = new Queue<PendingParticleData>();
        }

        /* ------------------------------------------------------------------------------------------------------
			-- InitFollowed --

			This method will be invoked for each particle to be followed (system A) when it is born.

            Causes the follower particles to be emitted and creates pending queue data entries so
            that each follower particle will know which particle to follow.
		   ------------------------------------------------------------------------------------------------------- */
        public void InitFollowed(ParticleEventDispatcher.ParticleBirthInfo eventInfo) {
            workFollowedData = new FollowedData();

            workFollowedData.velocity = eventInfo.dispatcher.GetTotalVelocity(eventInfo.particleID);
            workFollowedData.position = eventInfo.particle.position;
            workFollowedData.remainingLifetime = eventInfo.particle.remainingLifetime;

            // Record followed particle data with dispatcher.
            eventInfo.dispatcher.SetClientData(eventInfo.particleID, workFollowedData);

            int numFollowers = Random.Range(minFollowers, maxFollowers + 1);

            // Generate a pending queue entry for each follower particle.
            for (int i = 0; i < numFollowers; i++) {

                // Queue up this particle so that a follower particle will be assigned.
                workPendingParticleData.particleID = eventInfo.particleID;
                workPendingParticleData.followerDistance = Random.Range(minDistance, maxDistance);
                pendingParticlesToFollow.Enqueue(workPendingParticleData);

                emitParams.position = GetFollowerTargetPosition(workFollowedData.position, workFollowedData.velocity,
                                                          workPendingParticleData.followerDistance);
                emitParams.startLifetime = eventInfo.particle.startLifetime - 0.01f;

                // Emit the follower particles from the follower particle system.
                followers.Emit(emitParams, 1);
            }
        }

        /* ------------------------------------------------------------------------------------------------------
            -- InitFollower --

            This method will be invoked for each follower particle (system B) when it is born.

            Causes the follower particle to select a particle from system A to follow and records the 
            particleID of that particle.
           ------------------------------------------------------------------------------------------------------- */
        public void InitFollower(ParticleEventDispatcher.ParticleBirthInfo eventInfo) {
            if (pendingParticlesToFollow.Count > 0) {

                workFollowerData = new FollowerData();
                workPendingParticleData = pendingParticlesToFollow.Dequeue();
                workFollowerData.targetParticleID = workPendingParticleData.particleID;
                workFollowerData.followDistance = workPendingParticleData.followerDistance;

                // Record follower data with dispatcher.
                eventInfo.dispatcher.SetClientData(eventInfo.particleID, workFollowerData);
            }
        }

        /* ------------------------------------------------------------------------------------------------------
			-- Follow --

			This method will be invoked for every follower particle (system B) for each frame.
		   ------------------------------------------------------------------------------------------------------- */
        public void Follow(ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {
            // Get the follower data for this particle and the particle data.
            workFollowerData = eventInfo.dispatcher.GetClientData(eventInfo.particleID) as FollowerData;

            if (workFollowerData != null) {
                workParticle = eventInfo.particles[eventInfo.index];

                // Get the client data of the followed particle.
                workFollowedData =
                    followedDispatcher.GetClientData(workFollowerData.targetParticleID) as FollowedData;

                // Set follower particle position.
                workParticle.position = GetFollowerTargetPosition(workFollowedData.position, workFollowedData.velocity,
                                                            workFollowerData.followDistance);

                eventInfo.particles[eventInfo.index] = workParticle;
            }
        }


        /* ------------------------------------------------------------------------------------------------------
			-- UpdateFollowed --

			This method will be invoked for every followed particle (system A) for each frame.
		   ------------------------------------------------------------------------------------------------------- */
        public void UpdateFollowed(ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {
            // Get the followed data for this particle.
            workFollowedData =
                eventInfo.dispatcher.GetClientData(eventInfo.particleID) as FollowedData;

            // Smooth the followed velocity vector to control the abruptness of angular position changes
            // of the following particle.
            workFollowedData.velocity = Vector3.Lerp(workFollowedData.velocity,
                                                     eventInfo.dispatcher.GetTotalVelocity(eventInfo.particleID),
                                                     Time.deltaTime * actualSmoothing);

            workFollowedData.position = eventInfo.particle.position;
        }


        /* ------------------------------------------------------------------------------------------------------
			-- GetFollowerTargetPosition --

		   ------------------------------------------------------------------------------------------------------- */
        private Vector3 GetFollowerTargetPosition(Vector3 followedPosition, Vector3 followedVelocity, float distance) {
            return (-Vector3.Normalize(followedVelocity) * distance + followedPosition);
        }
    }
}
