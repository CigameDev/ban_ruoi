using UnityEngine; 
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_BounceParticle --
		
		This script serves as an event handler for Participle particle events.

		Each particle in the system will have it velocity flipped every N seconds, where N
		is a value between minTimeLived and maxTimeLived. Since we are using individual particle 
		triggers for this effect, each particle can have its own bounce period.

		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_BounceParticle : MonoBehaviour { 

		[Tooltip("The minimum time for the time lived trigger to add.")]
		public float minTimeLived = 1;

		[Tooltip("The maximum time for the time lived trigger to add.")]
		public float maxTimeLived = 20;

		/* ------------------------------------------------------------------------------------------------------*/
	
		private float targetTime;
		private ParticleSystem.Particle workParticle;
		 

		/* ------------------------------------------------------------------------------------------------------
			-- AddTrigger --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void AddTrigger(ParticleEventDispatcher.ParticleBirthInfo eventInfo) {

			targetTime = Random.Range(minTimeLived, maxTimeLived);

			eventInfo.dispatcher.AddParticleTimeLivedRepeatByIncrement(eventInfo.particleID,
				0.1f, targetTime, targetTime, 0, FlipVelocity, "Flip Particle Velocity");

		}

		/* ------------------------------------------------------------------------------------------------------
			-- Flip Velocity --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void FlipVelocity (ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			workParticle = eventInfo.particles[eventInfo.index];
			workParticle.velocity = -workParticle.velocity;
			eventInfo.particles[eventInfo.index] = workParticle;

		}
	}
}
