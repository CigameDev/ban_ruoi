using UnityEngine; 
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;

namespace CogentWhir.Participle.Examples {

    /* -----------------------------------------------------------------------------------------------------
		-- EH_Test_Multiple_Particle_Updates_Per_Frame --
		
		This script serves as an event handler for Participle particle events.  It is intended to test 
        Participle handling of multiple updates to particle data during the same frame by event handlers.
        The script contains two frame event handlers, both of which use the eventInfo.particle structure
        to get the current position of the particle.  One event handler updates the X position of the 
        particle, the other the Y position.  The particle should move at a 45 degree angle in the X-Y
        plane when eventInfo.particle is being properly kept up to date for each event handler invocation.

		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

    public class EH_Test_Multiple_Particle_Updates_Per_Frame : MonoBehaviour {

        [Tooltip("Speed of particle movement.")]
        public float speed = 1;

        /* ------------------------------------------------------------------------------------------------------*/



        /* ------------------------------------------------------------------------------------------------------
			-- UpdatePositionA --
			
		   ------------------------------------------------------------------------------------------------------- */
        public void UpdatePositionA (ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

            ParticleSystem.Particle workParticle = eventInfo.particle;
            Vector3 newPos = workParticle.position;
            newPos.x += speed * Time.deltaTime;
            workParticle.position = newPos;
            eventInfo.particles[eventInfo.index] = workParticle;

		}

        /* ------------------------------------------------------------------------------------------------------
			-- UpdatePositionB --
			
		   ------------------------------------------------------------------------------------------------------- */
        public void UpdatePositionB(ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

            ParticleSystem.Particle workParticle = eventInfo.particle;
            Vector3 newPos = workParticle.position;
            newPos.y += speed * Time.deltaTime;
            workParticle.position = newPos;
            eventInfo.particles[eventInfo.index] = workParticle;

        }
    }
}
