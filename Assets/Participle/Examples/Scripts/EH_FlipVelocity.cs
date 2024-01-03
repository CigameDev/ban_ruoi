using UnityEngine; 
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_FlipVelocity --
		
		This script serves as an event handler for Participle particle events.

		The event particle will have its velocity reversed each time the event handler
		is invoked.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_FlipVelocity : MonoBehaviour { 


		/* ------------------------------------------------------------------------------------------------------*/
	
		private ParticleSystem.Particle workParticle;
		 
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
