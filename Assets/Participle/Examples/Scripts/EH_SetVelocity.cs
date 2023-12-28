using UnityEngine; 
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_SetVelocity --
		
		This script serves as an event handler for Participle particle events.

		Sets the velocity to the specified target value for the particle specified in the event.

		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_SetVelocity : MonoBehaviour { 

		[Tooltip("The new velocity to set for the event particle.")]
		public Vector3 targetVelocity = Vector3.zero;


		/* ------------------------------------------------------------------------------------------------------*/

		private ParticleSystem.Particle workParticle;

		/* ------------------------------------------------------------------------------------------------------
			-- SetVelocity --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void SetVelocity (ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			// Set the event particle's velocity.
			workParticle = eventInfo.particles[eventInfo.index];
			workParticle.velocity = targetVelocity;
			eventInfo.particles[eventInfo.index] = workParticle;

		}
	}
}
