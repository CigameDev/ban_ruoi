using UnityEngine; 
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;
using CogentWhir.Participle.Utilities;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_PaintBalls --
		
		This script serves as an event handler for Participle particle events.

		Each particle emitted from the main system will trigger a "splash" when it encounters
		one of the colliders listed in the trigger modules of the system. When the splash
		occurs, the splashPrefab particle system is spawned. It uses a one shot 
		distance traveled trigger on each particle to scatter the particles some distance
		between minSplashDistance and maxSplashDistance.

		After the splash particles have arrived at their target distance traveled, a drip particle
		system is spawned to produce a drip trail. 

		Place this script on the game object that also contains the main particle system 
		and the particle event dispatcher.

		NOTE:  This script is a variation of EH_MakeSplashes that was changed to respond to 
		collision triggers and to use a drip particle system per splash instead of a global
		drip system. The per splash drip system allows more flexibility and is specifically
		used to allow the noise module to be turned off for drips on a per splash basis.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_PaintBalls : MonoBehaviour { 

		[Tooltip("The minimum splash distance.")]
		public float minSplashDistance = 1;

		[Tooltip("The maximum splash distance.")]
		public float maxSplashDistance = 4;

		[Tooltip("The particle system prefab that will spawn to create a splash.")]
		public ParticleSystem splashPrefab;

		[Tooltip("The particle system prefab used to create drip trails.")]
		public ParticleSystem dripPrefab;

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
		private ParticleSystem mainSystem;
		private ParticleSystemRenderer mainRenderer;

		// Splash particle system components.
		private ParticleSystem splashSystem;
		private ParticleSystemRenderer splashRenderer;
		private ParticleSystem.MainModule splashMain;
		private ParticleSystem.MinMaxGradient splashGrad;
		private ParticleEventDispatcher splashDispatcher;
		 
		// Drip particle system components.
		private ParticleSystem dripSystem;
		private ParticleSystemRenderer dripRenderer;

		// Drip particle emission parameters.
		private ParticleSystem.EmitParams workParams;
		private ParticleSystem.EmitParams startParams;

		private Vector3 dripPos;

		// For use when being used with the built-in particle system triggers module.
		// These lists are used to contain the particles which match
		// the trigger conditions each frame.
		private List<ParticleSystem.Particle> enterList;

		// Data we will store on a per particle basis in each splash system to connect it
		// with its associated drip system.
		private class SplashData : ParticleInfoClientData {

			public ParticleSystem dripSystem;
		}

		// Incremented for each new splash and drip system spawned.  Ensures that new
		// paint renders over old paint.
		private int renderSortLayer = 0;

		public void Start() {

			enterList = new List<ParticleSystem.Particle>();

			mainSystem = this.GetComponent<ParticleSystem>();
			mainRenderer = this.GetComponent<ParticleSystemRenderer>();
			mainRenderer.sharedMaterial = mainMat;

			startParams = new ParticleSystem.EmitParams();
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

			// Get the drip system associated with this splash from the stored client data.
			SplashData splashData = (SplashData)eventInfo.clientData;

			// Set drip position to event particle position.
			dripPos = ParticleHelper.ParticlePositionToWorldSpace(eventInfo.particleSystem, workParticle.position);
			dripPos = ParticleHelper.WorldPositionToParticleSpace(splashData.dripSystem, dripPos);
			workParams.position = dripPos;

			// Set other drip properties from the event particle.
			workParams.startColor = workParticle.GetCurrentColor(eventInfo.particleSystem);
			workParams.startSize = workParticle.GetCurrentSize(eventInfo.particleSystem);

			// Emit a drip particle with the desired parameters.
			splashData.dripSystem.Emit(workParams, 1);

			// We're done with the event particle now. Kill it.
			workParticle.remainingLifetime = 0;
			eventInfo.particles[eventInfo.index] = workParticle;
		}

		public void OnParticleTrigger()
		{

			// get the particles which matched the collision trigger conditions this frame
			int numEnter = mainSystem.GetTriggerParticles(ParticleSystemTriggerEventType.Enter, 
				enterList);

			//print("OnParticleTrigger called... num Entered=" + numEnter);


			// Iterate through the particles which entered a trigger collider.
			for (int i = 0; i < numEnter; i++) {
				
				workParticle = enterList[i];

				// We only know that the particle entered some trigger.  To find out which one,
				// we do call OverlapSphere.
				Vector3 particlePos = ParticleHelper.ParticlePositionToWorldSpace(mainSystem, workParticle.position);
				Collider[] hitColliders = Physics.OverlapSphere(particlePos, 
					workParticle.GetCurrentSize(mainSystem));

				if (hitColliders.Length > 0) {
					// We're only going to use the first one.
					Collider hitCollider = hitColliders[0];

					// Create a splash effect at the collision location.
					CreateSplashSystem(mainSystem, workParticle, 
						ParticleHelper.ParticlePositionToWorldSpace(mainSystem, workParticle.position),
						hitCollider.transform.rotation);

					// We're done with this particle now. Kill it.
					workParticle.remainingLifetime = 0;
					enterList[i] = workParticle;
				}

			}
				

			// re-assign the modified particles back into the particle system
			mainSystem.SetTriggerParticles(ParticleSystemTriggerEventType.Enter, enterList);
		}

		/* ------------------------------------------------------------------------------------------------------
			-- CreateSplashSystem --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void CreateSplashSystem(ParticleSystem partSystem, ParticleSystem.Particle particle, 
			Vector3 position, Quaternion rotation) {

			// Spawn the prefab splash effect.
			splashSystem = Instantiate(splashPrefab, position, rotation);

			// We want the color of the splash particles to be the same as the event particle.
			splashMain = splashSystem.main;
			splashGrad = splashMain.startColor;
			splashGrad.color = workParticle.GetCurrentColor(partSystem);
			splashMain.startColor = splashGrad;

			// And the starting size to be the same as the event particle.
			splashMain.startSize = workParticle.GetCurrentSize(partSystem);

			// Set splash particles to specified material.
			splashRenderer = splashSystem.GetComponent<ParticleSystemRenderer>();
			splashRenderer.sharedMaterial = splashMat;
			splashRenderer.sortingOrder = renderSortLayer;
			renderSortLayer++;

			// Now create a global distance traveled event trigger for this system.
			// This trigger will determine how far the splash particles travel and cause
			// the drips to be created.
			splashDistance = Random.Range(minSplashDistance, maxSplashDistance);
			splashDispatcher = splashSystem.GetComponent<ParticleEventDispatcher>();
			splashDispatcher.AddGlobalDistanceTraveledOneShot(0.5f, splashDistance,
				MakeDrips, "Make Drips", false);

			// Spawn the drip particle prefab that will be used for this splash.
			dripSystem = Instantiate(dripPrefab, position, rotation);

			// Set up the particle and trail materials for the drips.
			dripRenderer = dripSystem.GetComponent<ParticleSystemRenderer>();
			dripRenderer.sharedMaterial = splashMat;
			dripRenderer.trailMaterial = trailMat;
			dripRenderer.sortingOrder = renderSortLayer;
			renderSortLayer++;

			// Set the default client data for the splash system, so that when
			// the MakeDrips event handler is invoked it knows which drip system to use.
			SplashData defaultSplashData = new SplashData();
			defaultSplashData.dripSystem = dripSystem;
			splashDispatcher.SetDefaultClientData(defaultSplashData);

		}
	}
}
