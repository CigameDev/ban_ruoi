using UnityEngine; 
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_GrabVelocity --
		
		This script serves as an event handler for Participle particle events.

		Randomly select another particle and assign its velocity to the event particle.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_GrabVelocity : MonoBehaviour { 


		/* ------------------------------------------------------------------------------------------------------*/

		private ParticleSystem.Particle workParticle;

		/* ------------------------------------------------------------------------------------------------------
			-- GrabVelocity --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void GrabVelocity (ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			if (eventInfo.particleSystem.particleCount > 1) {

				// Randomly choose another particle.
				int otherIndex = eventInfo.index;
				while (otherIndex == eventInfo.index) {
					otherIndex = Random.Range(0, eventInfo.particleSystem.particleCount);
				}

				// Set the event particle's velocity to the other particle's velocity.
				workParticle = eventInfo.particles[eventInfo.index];
				workParticle.velocity = eventInfo.particles[otherIndex].velocity;
				eventInfo.particles[eventInfo.index] = workParticle;
			}
		}
	}
}
