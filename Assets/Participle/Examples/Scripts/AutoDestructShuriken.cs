using UnityEngine; 
using System.Collections; 
using System.Collections.Generic;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- AutoDestructShuriken --
		
		This script destroys a Shuriken particle system when it no longer has active particles.
	   ------------------------------------------------------------------------------------------------------ */

	public class AutoDestructShuriken : MonoBehaviour { 
		
		// Current particle system object.
		private ParticleSystem partSystem;

		private bool pendingDestruction = false;

		public void Start() {
			
			// Get refs to the particle system components.
			partSystem = this.GetComponent<ParticleSystem>();	

		}

		public void Update() {

			if (!partSystem.IsAlive() && !pendingDestruction) {

				Destroy(this.gameObject);
				pendingDestruction = true;

			}
		}
	}
}
