using UnityEngine; 
using System.Collections;
using System.Collections.Generic;
using CogentWhir.Participle;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_StopNoise --
		
		This script serves as an event handler for Participle particle events.

		Turns off the noise module for the particle system if it's currently enabled. Using this
		event handler with particle events is less than ideal because it will be called repeatedly,
		but it is effective. The problem being addressed is that noise cannot be turned on/off
		on a per particle basis, so for now we turn it off for the entire system when we are more
		or less done with it.

		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_StopNoise : MonoBehaviour { 

		private ParticleSystem.NoiseModule noise;

		/* ------------------------------------------------------------------------------------------------------
			-- StopNoise --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void StopNoise (ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			noise = eventInfo.particleSystem.noise;
			if (noise.enabled) {
				noise.enabled = false;
			}

		}
	}
}
