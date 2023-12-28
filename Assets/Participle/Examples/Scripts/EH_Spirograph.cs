using UnityEngine; 
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;
using CogentWhir.Participle.Utilities;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_Spirograph --
		
		This script implements "spirograph" effects using a particle system.

		Causes particles to travel in circles in the x-y plane around the position at which
		they were spawned and rotates the entire particle system.

		Place this script on the game object that also contains a particle system and a 
        Participle particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_Spirograph : MonoBehaviour { 

		// The direction of travel around the circle for each particle.
		// As viewed from the particle system local space -Z axis.
		public enum CircleDirection {
			Clockwise,
			CounterClockwise,
			Random
		}

        [Tooltip("The radius of the circle that defines the size of the effect.")]
        public float outerRadius = 4;

        [Tooltip("The minimum radius of the circle traveled by each particle.")]
		public float minInnerRadius = 1;

        [Tooltip("The maximum radius of the circle traveled by each particle.")]
        public float maxInnerRadius = 5;

        [Tooltip("Minimum speed each particle travels its circle.")]
        public float minInnerSpeed = 1;

        [Tooltip("Maximum speed each particle travels its circle.")]
        public float maxInnerSpeed = 1;

        [Tooltip("Minimum number of tracing particles.")]
        public int minParticles = 2;

        [Tooltip("Maximum number of tracing particles.")]
        public int maxParticles = 8;

        [Tooltip("The direction of travel around the circle.")]
		public CircleDirection direction = CircleDirection.Clockwise;

        [Tooltip("Lifetime in seconds of each spirograph effect.")]
        public float lifetime = 20;

        [Tooltip("Fade out time for the effect when it is stopped.")]
        public float fadeOutTime = 0;

        /* ------------------------------------------------------------------------------------------------------*/

        // Data we will store on a per particle basis using the particle event dispatcher.
        private class CircleData : ParticleInfoClientData {
			public Vector3 center;
            public float angle;
			public float speed;
			public int direction;
		}

		private CircleData workCircleData;
		private ParticleSystem.Particle workParticle;
		private Vector3 workPosition;

        private ParticleSystem partSys;
        private ParticleSystem.MainModule partMain;
        private ParticleSystem.MinMaxCurve speedCurve;

        private const float TwoPI = 2 * Mathf.PI;

        // Number of particles used for tracing the current effect.
        private int numParticles = 0;

        // Increment between particles on the outer circle in radians.
        private float angleIncrement = 0;

        // The selected inner circle radius.
        private float innerRadius = 0;

        // Speed at which particles are traveling their inner circles.
        private float innerSpeed = 0;

        // Dictionary to keep track of the outer circle position for each emitted particle.
        // We need to pass information about the particle's starting position from the EmitParticles 
        // method to the InitCircle method.  This dictionary is how we do it.
        // When the particle is emitted, its innerCirclePos is used as the key to store its
        // outerCirclePos as the value. When InitCircle is invoked by the particle event dispatcher
        // for the particle's birth event, we use this dictionary to obtain its outerCirclePos 
        // i.e. the center of each inner circle.
        private Dictionary<(float, float), Vector3> circleCenters = null;

       
        private void StartEffect() {

            if (circleCenters == null) {
                circleCenters = new Dictionary<(float, float), Vector3>();
            }

            partSys.Play();

            numParticles = Random.Range(minParticles, maxParticles + 1);
            angleIncrement = TwoPI / numParticles;

            innerRadius = Random.Range(minInnerRadius, maxInnerRadius);
            innerSpeed = Random.Range(minInnerSpeed, maxInnerSpeed);

            EmitParticles();

        }

        private void FadeInEffect() {

            // Nothing to do.
            // Fade in effect will occur by virtue of the particle system ColorOverLifetime setting.
        }

        private void FadeOutEffect() {

            // Loop thru the current particles and set their remaining lifetimes to 
            // the specified fade time.
            ParticleSystem.Particle[] particles = new ParticleSystem.Particle[partSys.particleCount];
            partSys.GetParticles(particles);
            for (int i = 0; i < particles.Length; i++) {
                particles[i].remainingLifetime = fadeOutTime;
            }
            partSys.SetParticles(particles);

        }

        private void StopEffect() {

            partSys.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            circleCenters.Clear();
        }

        private IEnumerator RunEffect() {

            while (true) {

                yield return new WaitForSeconds(2);

                StartEffect();
                yield return new WaitForSeconds(lifetime);

                FadeOutEffect();
                yield return new WaitForSeconds(fadeOutTime);

                StopEffect();
                yield return new WaitForSeconds(1.0f);
            }
        }

        private void Awake() {

            partSys = this.GetComponent<ParticleSystem>();
            partMain = partSys.main;
            speedCurve = partMain.startSpeed;
            speedCurve.constant = Random.Range(minInnerSpeed, maxInnerSpeed);
            partMain.startSpeed = speedCurve;

        }

        private void Start() {

            StartCoroutine(RunEffect());

        }

        private void EmitParticles() {

            //print("EH_Spirograph - EmitParticles called...");

            ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams();

            Vector3 outerCirclePos = Vector3.zero;
            Vector3 innerCirclePos = Vector3.zero;
            for (int i = 0; i < numParticles; i++) {

                outerCirclePos = GetCirclePosition(Vector3.zero, outerRadius, i * angleIncrement);
                innerCirclePos = GetCirclePosition(outerCirclePos, innerRadius, 0);
                innerCirclePos.z -= 0.1f;
                //print("EH_Spirograph - EmitParticles outerCirclePos=" + outerCirclePos + " innerCirclePos=" + innerCirclePos);
                emitParams.position = innerCirclePos;
                partSys.Emit(emitParams, 1);

                circleCenters.Add((innerCirclePos.x, innerCirclePos.y), outerCirclePos);
                //Debug.Log("EH_Spirograph - EmitParticles: circleCenters entry key=" + innerCirclePos + " value=" + outerCirclePos);
            }

            //foreach ((float, float) key in circleCenters.Keys) {
            //    print("key item1=" + key.Item1 + " key item2=" + key.Item2);
            //}

        }

        /* ------------------------------------------------------------------------------------------------------
			-- InitCircle --

			This method will be invoked for each particle when it is born.
		   ------------------------------------------------------------------------------------------------------- */
        public void InitCircle(ParticleEventDispatcher.ParticleBirthInfo eventInfo) {

            //print("EH_Spirograph - InitCircle called...");

            workCircleData = new CircleData();

            // Get the initial speed of the particle.
            workCircleData.speed = innerSpeed;

            // Starting angle for inner circle position.
            workCircleData.angle = 0;

			// Recover the outer circle position component of the spawn location.
            // This is the center of the inner circle for this particle.
            if (circleCenters.ContainsKey((eventInfo.particle.position.x, eventInfo.particle.position.y))) {
                workCircleData.center = circleCenters[(eventInfo.particle.position.x, eventInfo.particle.position.y)];
            } else {
                Debug.LogError("EH_Spirograph - InitCircle: no circleCenters entry for key (" + eventInfo.particle.position.x + "," 
                    + eventInfo.particle.position.y + ")");
            }
            workCircleData.center.z -= 0.1f;

            // Set the direction for the circle.
            if (direction == CircleDirection.Random) {
                workCircleData.direction = ParticleHelper.RandomSign();
            } else if (direction == CircleDirection.Clockwise) {
                workCircleData.direction = -1;
            } else if (direction == CircleDirection.CounterClockwise) {
                workCircleData.direction = 1;
            }

			// Record state data with dispatcher.
			eventInfo.dispatcher.SetClientData(eventInfo.particleID, workCircleData);

		}

			
		/* ------------------------------------------------------------------------------------------------------
			-- SetPosition --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void SetPosition(ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			// Equation of circle.
			// (a,b) => x,y coords of spawn location of particle (center).
			// r => radius of circle
			// t => angle; we use time * initial particle speed
			// x = a + r * cos(t)
			// y = b + r * sin(t)

			// Get the circle data for this particle from the dispatcher.
			workCircleData = eventInfo.dispatcher.GetClientData(eventInfo.particleID) as CircleData;

			// Set the event particle's position.
			workParticle = eventInfo.particle;
			workParticle.position = GetCirclePosition(workCircleData.center, innerRadius, workCircleData.angle);

            workCircleData.angle += Time.deltaTime * workCircleData.speed * workCircleData.direction;

            eventInfo.particles[eventInfo.index] = workParticle;

		}

		private Vector3 GetCirclePosition(Vector3 center, float radius, float angle) {

            //print("angle=" + angle);
			workPosition.z = center.z;
			workPosition.x = center.x + radius * Mathf.Cos(angle);
			workPosition.y = center.y + radius * Mathf.Sin(angle);
			return workPosition;
		}

    }
}
