using UnityEngine; 
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_EmitAtPosition --
		
		This script serves as an event handler for Participle particle events.

		Emits a new particle at the position of the particle specified in the event.

		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_EmitAtPosition : MonoBehaviour { 

		[Tooltip("The particle system from which particles will be emitted.")]
		public ParticleSystem emitSystem;

		[Tooltip("Will the emitted particle inherit the event particle's current velocity.")]
		public bool inheritVelocity = false;

		[Tooltip("Specify an offset from the parent particle position.")]
		public Vector3 offset = Vector3.zero;

		[Tooltip("Treat the offset as +/- random range specifier.")]
		public bool randomizeOffset = false;

		/* ------------------------------------------------------------------------------------------------------*/

		private ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams();
			
		/* ------------------------------------------------------------------------------------------------------
			-- EmitAtPosition --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void EmitAtPosition (ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			// Calculate random offset if requested.
			Vector3 posOffset = offset;
			if (randomizeOffset) {
				posOffset.x = Random.Range(-offset.x, offset.x);
				posOffset.y = Random.Range(-offset.y, offset.y);
				posOffset.z = Random.Range(-offset.z, offset.z);
			}

			// Emit new particle at event particle's position plus optional offset.
			emitParams.position = eventInfo.particle.position + posOffset;
			if (inheritVelocity) {
				emitParams.velocity = eventInfo.particle.velocity;
			}
			emitSystem.Emit(emitParams, 1);
		}
	}
}
