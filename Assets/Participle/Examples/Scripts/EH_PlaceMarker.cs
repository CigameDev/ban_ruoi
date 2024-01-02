using UnityEngine; 
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;
using CogentWhir.Participle.Utilities;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_PlaceMarker --
		
		This script serves as an event handler for Participle particle events.

		Places a particle "marker" at the position of the particle specified in the event.
		The marker particle is emitted from the particle system specified by the markerSystem
		property.

		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_PlaceMarker : MonoBehaviour { 

		[Tooltip("The size of the marker particles.")]
		public float markerSize = 1.0f;

		[Tooltip("A set of materials from which the marker material will be chosen at random.")]
		public MaterialVat markerMaterialVat;

		[Tooltip("The particle system from which marker particles will be emitted.")]
		public ParticleSystem markerSystem;

		[Tooltip("Whether or not the marker particle will inherit the color of the event particle.")]
		public bool inheritColor = false;

		[Tooltip("Whether or not the marker particle will inherit the size of the event particle.")]
		public bool inheritSize = false;

		[Tooltip("Whether or not the marker particle will inherit the velocity of the event particle.")]
		public bool inheritVelocity = false;


		/* ------------------------------------------------------------------------------------------------------*/

		// Particle system components.
		private ParticleSystemRenderer markerRenderer;
		private ParticleSystem.MainModule markerMain;

		// The current set of particles from the marker particles system object.
		//private ParticleSystem.Particle[] markerParticles;

		private ParticleSystem.Particle workParticle;
		private ParticleSystem.EmitParams workParams;
		private ParticleSystem.EmitParams startParams;

		private Vector3 markerPos;

		public void Start () {

			markerRenderer = markerSystem.GetComponent<ParticleSystemRenderer>();
			markerRenderer.sharedMaterial = markerMaterialVat.GetRandom();
			markerMain = markerSystem.main;
			markerMain.startSize = markerSize;
			startParams = new ParticleSystem.EmitParams();
			startParams.startSize = markerSize;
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
				workParams.startColor = eventInfo.particle.GetCurrentColor(eventInfo.particleSystem);
			}
			// If requested, set marker particle size.
			if (inheritSize) {
				workParams.startSize = eventInfo.particle.GetCurrentSize(eventInfo.particleSystem);
			}
			// If requested, set marker particle velocity.
			if (inheritVelocity) {
				workParams.velocity = eventInfo.particle.velocity;
			}

			// Emit a marker particle with the desired parameters.
			markerSystem.Emit(workParams, 1);
		}
	}
}
