using UnityEngine; 
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle.Utilities;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_SpawnParticlePrefab --
		
		This script spawns a specified particle prefab at the position of the event particle.

		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_SpawnParticlePrefab : MonoBehaviour { 
		
		// This must be set to reference the prefab that contains the particle system
		// that will be spawned when the event handler is invoked.
		[Tooltip("The particle system prefab that will be spawned.")]
		public ParticleSystem particlePrefab;

		[Tooltip("The probability that a spawn will occur. In the range 0.0 -> 1.0.")]
		public float chanceToSpawn = 1.0f;

		/* ------------------------------------------------------------------------------------------------------*/

		// Spawned particle system components.
		private ParticleSystem spawnSystem;
		private ParticleSystemRenderer spawnRenderer;
		private ParticleSystem.MainModule spawnMain;
		private ParticleSystem.MinMaxGradient spawnGrad;

		private ParticleSystem.Particle workParticle;

		/* ------------------------------------------------------------------------------------------------------
			-- SpawnParticlePrefab : Birth Event Version --
			
			This function spawns a new particle effect system each time it's called.  The system 
			spawned is the prefab referenced by the public particlePrefab variable and is spawned
			at the position of the event particle.
			
		   ------------------------------------------------------------------------------------------------------- */
		public void SpawnParticlePrefab (ParticleEventDispatcher.ParticleBirthInfo eventInfo) {

			DoSpawn(eventInfo.particleSystem, eventInfo.particle);
		}

		/* ------------------------------------------------------------------------------------------------------
			-- SpawnParticlePrefab : Death Event Version --
			
			This function spawns a new particle effect system each time it's called.  The system 
			spawned is the prefab referenced by the public particlePrefab variable and is spawned
			at the position of the event particle.
			
		   ------------------------------------------------------------------------------------------------------- */
		public void SpawnParticlePrefab (ParticleEventDispatcher.ParticleDeathInfo eventInfo) {

			DoSpawn(eventInfo.particleSystem, eventInfo.particle);
		}

		/* ------------------------------------------------------------------------------------------------------
			-- SpawnParticlePrefab : Conditional Event Version --
			
			This function spawns a new particle effect system each time it's called.  The system 
			spawned is the prefab referenced by the public particlePrefab variable and is spawned
			at the position of the event particle.
			
		   ------------------------------------------------------------------------------------------------------- */
		public void SpawnParticlePrefab (ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			DoSpawn(eventInfo.particleSystem, eventInfo.particle);
		}

		private void DoSpawn(ParticleSystem partSystem, ParticleSystem.Particle eventParticle) {

			// Spawn this time?
			if (Random.Range(0.0f, 1.0f) > chanceToSpawn) {
				return;  //nope
			}

			// Instantiate the particle effect prefab.
			spawnSystem = Instantiate(particlePrefab, 
				this.transform.position, this.transform.rotation);

			spawnSystem.transform.position = ParticleHelper.ParticlePositionToWorldSpace(
				partSystem, eventParticle.position);

			// We want the color of the effect particles to be the same as the event particle.
			spawnMain = spawnSystem.main;
			spawnGrad = spawnMain.startColor;
			spawnGrad.color =  eventParticle.startColor;
			spawnMain.startColor = spawnGrad;
		}
	}
}
