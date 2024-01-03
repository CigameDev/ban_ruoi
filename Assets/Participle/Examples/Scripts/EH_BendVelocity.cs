using UnityEngine; 
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_BendVelocity --
		
		This script serves as an event handler for Participle particle events.

		Bends the velocity in a random direction, not to exceed the specified bend angle, 
		for the particle specified in the event. The magnitude of the velocity (i.e. particle speed)
		is not changed. Also, the particle size is set to a new value chosen at random from the specified
		range.

		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_BendVelocity : MonoBehaviour { 

		[Tooltip("The maximum amount the velocity angle will be bent.")]
		public float maxBendAngle = 45.0f;

		[Tooltip("The minimum size for the particle size change.")]
		public float minParticleSize = 1.0f;

		[Tooltip("The maximum size for the particle size change.")]
		public float maxParticleSize = 1.0f;

		/* ------------------------------------------------------------------------------------------------------*/

		private ParticleSystem.Particle workParticle;

		private float maxBendAngleInRadians;

		public void Start () {

			maxBendAngleInRadians = Mathf.Deg2Rad * maxBendAngle;
	
		}
			
		public void BendVelocity (ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			workParticle = eventInfo.particles[eventInfo.index];
			workParticle.velocity = Vector3.RotateTowards(workParticle.velocity,
				Random.insideUnitCircle * Vector3.Magnitude(workParticle.velocity),
				maxBendAngleInRadians, 0);
			workParticle.startSize = Random.Range(minParticleSize, maxParticleSize);
			eventInfo.particles[eventInfo.index] = workParticle;

		}
			
	}
}
