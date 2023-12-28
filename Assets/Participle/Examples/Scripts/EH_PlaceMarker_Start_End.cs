using UnityEngine; 
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;
using CogentWhir.Participle.Utilities;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_PlaceMarker_Start_End --
		
		This script serves as an event handler for Participle particle events.

		Places a particle "marker" at the position of the particle specified in the event.
		The marker particle is emitted from the particle system specified by the markerSystem
		property.

		Place this script on the game object that also contains the particle event dispatcher.

		This version of PlaceMarker demonstrates how the dispatcher frame start/end events 
		can be used in a script. It is functionally equivalent to EH_PlaceMarker, though 
		EH_PlaceMarker is preferred because it is a simpler implementation.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_PlaceMarker_Start_End : MonoBehaviour { 

		[Tooltip("The size of the marker particles.")]
		public float markerSize = 1.0f;

		[Tooltip("A set of materials from which the marker material will be chosen at random.")]
		public MaterialVat markerMaterialVat;

		[Tooltip("The particle system from which marker particles will be emitted.")]
		public ParticleSystem markerSystem;

		[Tooltip("Whether or not the marker particle will inherit the start color of the event particle.")]
		public bool inheritColor = false;


		/* ------------------------------------------------------------------------------------------------------*/

		// Particle system components.
		private ParticleSystemRenderer markerRenderer;
		private ParticleSystem.MainModule markerMain;

		// The current set of particles from the marker particles system object.
		//private ParticleSystem.Particle[] markerParticles;

		// The list of marker particles we will add for the current frame.
		private List<ParticleSystem.EmitParams> newParticles;

		private ParticleSystem.Particle workParticle;
		private ParticleSystem.EmitParams workParams;
		private ParticleSystem.EmitParams startParams;

		private Vector3 markerPos;

		public void Start () {

			markerRenderer = markerSystem.GetComponent<ParticleSystemRenderer>();
			markerRenderer.sharedMaterial = markerMaterialVat.GetRandom();
			markerMain = markerSystem.main;
			markerMain.startSize = markerSize;
			//markerParticles = new ParticleSystem.Particle[markerSystem.main.maxParticles];
			newParticles = new List<ParticleSystem.EmitParams>(markerSystem.main.maxParticles);
			startParams = new ParticleSystem.EmitParams();
			startParams.startSize = markerSize;
		}

		/* ------------------------------------------------------------------------------------------------------
			-- InitPlaceMarkerForFrame --

		   ------------------------------------------------------------------------------------------------------- */
		public void InitPlaceMarkerForFrame (ParticleEventDispatcher.DispatcherFrameStartInfo eventInfo) {

			// Clear particles from previous frame.
			newParticles.Clear();
		}			

		/* ------------------------------------------------------------------------------------------------------
			-- FinalizePlaceMarkerForFrame --

		   ------------------------------------------------------------------------------------------------------- */
		public void FinalizePlaceMarkerForFrame (ParticleEventDispatcher.DispatcherFrameEndInfo eventInfo) {

			if (newParticles.Count > 0) {

				// Loop thru the new particles list and emit a particle for each.
				foreach (ParticleSystem.EmitParams newParticle in newParticles) {
					markerSystem.Emit(newParticle, 1);
				}
			}

		}		

		/* ------------------------------------------------------------------------------------------------------
			-- PlaceMarker --

		   ------------------------------------------------------------------------------------------------------- */
		public void PlaceMarker (ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			// Reset working emit params.
			workParams = startParams;

			// Set marker position to event particle position.
			markerPos = ParticleHelper.ParticlePositionToWorldSpace(eventInfo.particleSystem, eventInfo.particle.position);
			markerPos = ParticleHelper.WorldPositionToParticleSpace(markerSystem, markerPos);
			workParams.position = markerPos;

			// If requested, set marker particle color.
			if (inheritColor) {
				workParams.startColor = eventInfo.particle.startColor;
			}

			// Add to list.
			newParticles.Add(workParams);

		}
	}
}
