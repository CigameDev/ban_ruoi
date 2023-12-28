using UnityEngine; 
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;
using CogentWhir.Participle.Utilities;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_MakeSplashes --
		
		This script serves as an event handler for Participle particle events.

		Each particle in the system will trigger a "splash" at a size N, where N
		is a value between minSplashSize and maxSplashSize. Since we are using individual particle 
		triggers for this effect, each main particle can have its own individual size at which
		a splash occurs.

		Any time a particle reaches its target size it will emit a "splash", creating a particle
		prefab system that will inherit the particle's size and color. Each particle in the splash 
		effect uses the global drip particle system to create drip trails.

		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_MakeSplashes : MonoBehaviour { 

		[Tooltip("The minimum particle size to trigger a splash.")]
		public float minSplashSize = 1;

		[Tooltip("The maximum particle size to trigger a splash.")]
		public float maxSplashSize = 4;

		[Tooltip("The minimum splash distance.")]
		public float minSplashDistance = 1;

		[Tooltip("The maximum splash distance.")]
		public float maxSplashDistance = 4;

		[Tooltip("The particle system prefab that will spawn to create a splash.")]
		public ParticleSystem splashPrefab;

		[Tooltip("The particle system used to create drip trails.")]
		public ParticleSystem dripSystem;

		[Tooltip("The material used for the main particle.")]
		public Material mainMat;

		[Tooltip("The material used for the splash particles.")]
		public Material splashMat;

		[Tooltip("The material used for the drip trails.")]
		public Material trailMat;

		/* ------------------------------------------------------------------------------------------------------*/
	
		private float targetSize;
		private float splashDistance;
		private ParticleSystem.Particle workParticle;

		// Main particle system components.
		private ParticleSystemRenderer mainRenderer;

		// Splash particle system components.
		private ParticleSystem spawnSystem;
		private ParticleSystemRenderer spawnRenderer;
		private ParticleSystem.MainModule spawnMain;
		private ParticleSystem.MinMaxGradient spawnGrad;
		private ParticleEventDispatcher spawnDispatcher;
		 
		// Drip particle system components.
		private ParticleSystemRenderer dripRenderer;

		// Drip particle emission parameters.
		private ParticleSystem.EmitParams workParams;
		private ParticleSystem.EmitParams startParams;

		private Vector3 dripPos;

		public void Start() {

			mainRenderer = this.GetComponent<ParticleSystemRenderer>();
			mainRenderer.sharedMaterial = mainMat;

			dripRenderer = dripSystem.GetComponent<ParticleSystemRenderer>();
			dripRenderer.sharedMaterial = splashMat;
			dripRenderer.trailMaterial = trailMat;

			startParams = new ParticleSystem.EmitParams();
		}

		/* ------------------------------------------------------------------------------------------------------
			-- AddSplashTrigger --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void AddSplashTrigger(ParticleEventDispatcher.ParticleBirthInfo eventInfo) {

			targetSize = Random.Range(minSplashSize, maxSplashSize);

			eventInfo.dispatcher.AddParticleSizeRepeat(eventInfo.particleID,
				0.2f, targetSize, 0, MakeSplash, "Make Splash");

		}

		/* ------------------------------------------------------------------------------------------------------
			-- MakeSplash --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void MakeSplash(ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {


			// Create the prefab splash effect.
			CreateSplashSystem(eventInfo.particleSystem, eventInfo.particle, 
				ParticleHelper.ParticlePositionToWorldSpace(eventInfo.particleSystem, eventInfo.particle.position),
				this.transform.rotation);
		}

		/* ------------------------------------------------------------------------------------------------------
			-- MakeDrips --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void MakeDrips(ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			workParticle = eventInfo.particles[eventInfo.index];

			// Reset working emit params.
			workParams = startParams;

			// Set drip position to event particle position.
			dripPos = ParticleHelper.ParticlePositionToWorldSpace(eventInfo.particleSystem, workParticle.position);
			dripPos = ParticleHelper.WorldPositionToParticleSpace(dripSystem, dripPos);
			workParams.position = dripPos;

			// Set other drip properties from the event particle.
			workParams.startColor = workParticle.GetCurrentColor(eventInfo.particleSystem);
			workParams.startSize = workParticle.GetCurrentSize(eventInfo.particleSystem);
			//workParams.velocity = new Vector3(0, -5, 0);

			// Emit a drip particle with the desired parameters.
			dripSystem.Emit(workParams, 1);

			// We're done with the event particle now. Kill it.
			workParticle.remainingLifetime = 0;
			eventInfo.particles[eventInfo.index] = workParticle;
		}


		/* ------------------------------------------------------------------------------------------------------
			-- CreateSplashSystem --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void CreateSplashSystem(ParticleSystem partSystem, ParticleSystem.Particle particle, 
			Vector3 position, Quaternion rotation) {

			// Spawn the prefab splash effect.
			spawnSystem = Instantiate(splashPrefab,	position, rotation);

			// We want the color of the splash particles to be the same as the event particle.
			spawnMain = spawnSystem.main;
			spawnGrad = spawnMain.startColor;
			spawnGrad.color = particle.GetCurrentColor(partSystem);
			spawnMain.startColor = spawnGrad;

			// And the starting size to be the same as the event particle.
			spawnMain.startSize = particle.GetCurrentSize(partSystem);

			// Set splash particles to specified material.
			spawnRenderer = spawnSystem.GetComponent<ParticleSystemRenderer>();
			spawnRenderer.sharedMaterial = splashMat;

			// Now create a global distance traveled event trigger for this system.
			// This trigger will determine how far the splash particles travel and cause
			// the drips to be created.
			splashDistance = Random.Range(minSplashDistance, maxSplashDistance);
			spawnDispatcher = spawnSystem.GetComponent<ParticleEventDispatcher>();
			spawnDispatcher.AddGlobalDistanceTraveledOneShot(0.5f, splashDistance,
				MakeDrips, "Make Drips", false);

		}
	}
}
