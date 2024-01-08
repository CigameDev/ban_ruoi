using UnityEngine; 
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_KillParticle --
		
		This script serves as an event handler for Participle particle events.

		Kills the particle specified in the event.

		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_KillParticle : MonoBehaviour { 

		/* ------------------------------------------------------------------------------------------------------*/

		// Particle system components.
		//private ParticleSystem mainSystem;

		// The current set of particles from the main particles system object.
		//private ParticleSystem.Particle[] mainParticles;

		private ParticleSystem.Particle workParticle;

		public void Start () {

			//mainSystem = this.GetComponent<ParticleSystem>();
			//mainParticles = new ParticleSystem.Particle[mainSystem.main.maxParticles];
		
		}
			
			
		/* ------------------------------------------------------------------------------------------------------
			-- SetVelocity --
			
		   ------------------------------------------------------------------------------------------------------- */
		/*
		public void KillParticle (ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			int numParticles = mainSystem.GetParticles(mainParticles);

			// Set the event particle's remaining lifetime to zero.
			workParticle = mainParticles[eventInfo.index];
			workParticle.remainingLifetime = 0;
			mainParticles[eventInfo.index] = workParticle;
			mainSystem.SetParticles(mainParticles, numParticles);

		}
		*/

		public void KillParticle (ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			// Set the event particle's remaining lifetime to zero.
			workParticle = eventInfo.particles[eventInfo.index];
			workParticle.remainingLifetime = 0;
			eventInfo.particles[eventInfo.index] = workParticle;

		}
	}
}
