using UnityEngine; 
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;
using CogentWhir.Participle.Utilities;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_Circle --
		
		This script serves as an event handler for Participle particle events.

		Causes particles to travel in circles in the x-y plane around the position at which
		they were spawned. Intended for use specifically with Frame events.

		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_Circle : MonoBehaviour { 

		// The direction of travel around the circle.
		// As viewed from the particle system local space -Z axis.
		public enum CircleDirection {
			Clockwise,
			CounterClockwise,
			Random
		}

		[Tooltip("The radius of the circle.")]
		public float radius = 1;

		[Tooltip("The direction of travel around the circle.")]
		public CircleDirection direction = CircleDirection.Clockwise;

		/* ------------------------------------------------------------------------------------------------------*/

		// Data we will store on a per particle basis using the particle event dispatcher.
		private class CircleData : ParticleInfoClientData {
			public Vector3 center;
			public float speed;
			public int direction;
		}

		private CircleData workCircleData;
		private ParticleSystem.Particle workParticle;
		private Vector3 workPosition;

		/* ------------------------------------------------------------------------------------------------------
			-- InitCircle --

			This method will be invoked for each particle when it is born.
		   ------------------------------------------------------------------------------------------------------- */
		public void InitCircle(ParticleEventDispatcher.ParticleBirthInfo eventInfo) {

			workCircleData = new CircleData();

			// Get the initial speed of the particle.
			workCircleData.speed = Vector3.Magnitude(eventInfo.particle.velocity);

			// Get the spawn location to be the center of the circle.
			workCircleData.center = eventInfo.particle.position;

			// Set the direction for the circle.
			if (direction == CircleDirection.Random) {
				workCircleData.direction = ParticleHelper.RandomSign();
			} else if (direction == CircleDirection.Clockwise) {
				workCircleData.direction = -1;
			} else if (direction == CircleDirection.CounterClockwise) {
				workCircleData.direction = 1;
			}

			// Put the particle on the circle so it doesn't "jump".
			workParticle = eventInfo.particles[eventInfo.index];
			workParticle.position = GetCirclePosition(workCircleData.center, radius, 
				Time.time * workCircleData.speed * workCircleData.direction);
			eventInfo.particles[eventInfo.index] = workParticle;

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
			workParticle = eventInfo.particles[eventInfo.index];
			workParticle.position = GetCirclePosition(workCircleData.center, radius, 
				Time.time * workCircleData.speed * workCircleData.direction);
			eventInfo.particles[eventInfo.index] = workParticle;

		}

		private Vector3 GetCirclePosition(Vector3 center, float radius, float angle) {

			workPosition.z = center.z;
			workPosition.x = center.x + radius * Mathf.Cos(angle);
			workPosition.y = center.y + radius * Mathf.Sin(angle);
			return workPosition;
		}
	}
}
