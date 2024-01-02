using UnityEngine; 
using System.Collections;
using System.Collections.Generic;
using CogentWhir.Participle;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_StopDispatch --
		
		This script serves as an event handler for Participle particle events.

		All further event detection and dispatch will be stopped for the particle specified in the event.

		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_StopDispatch : MonoBehaviour { 


		/* ------------------------------------------------------------------------------------------------------
			-- StopDispatch --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void StopDispatch (ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			// We're done with this particle, so disable any further event detection and dispatch for it.
			eventInfo.dispatcher.SetEventDispatch(eventInfo.particleID, false);

		}
	}
}
