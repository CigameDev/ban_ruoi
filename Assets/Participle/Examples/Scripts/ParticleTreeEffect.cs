using UnityEngine; 
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;


namespace CogentWhir.Participle.Examples {

	/* ----------------------------------------------------------------------------------------------
		-- ParticleTreeEffect --
	
		This script spawns "tree-like" particle effects.  
   	   ---------------------------------------------------------------------------------------------- */

	// Data we will store on a per particle basis using the particle event dispatcher.
	public class TreePerParticleData : ParticleInfoClientData {

		// Identifies which part of the tree a particle is associated with. 
		public enum TreePart {
			trunk,
			branch,
			leaf
		}

		public TreePart treePart;
	}

	public class ParticleTreeEffect : MonoBehaviour { 

		public enum NoiseMode {
			off,
			on,
			random
		}
			
		[Tooltip("Coordinate space in which the effect will be created.")]
		public ParticleSystemSimulationSpace space = ParticleSystemSimulationSpace.Local;

		/// This must be set to reference the particle effect prefab that will be
		/// spawned for the "trunk" of the tree. Only one of these will be spawned.
		[Tooltip("ParticleSystem prefab to use for the trunk.")]
		public ParticleSystem trunkPrefab;

		[Tooltip("The length of time in seconds the trunk will grow.")]
		public float trunkGrowthTime = 5.0f;

		[Tooltip("The time interval at which branches will split from the trunk.")]
		public float trunkSplitTime = 2.4f;

		[Tooltip("The World space orientation of the trunk.")]
		public Vector3 trunkOrientation = Vector3.zero;

		[Tooltip("Whether or not to enable the noise module for the trunk.")]
		public NoiseMode trunkNoise = NoiseMode.off;

		[Tooltip("ParticleSystem prefab to use for the branches.")]
		public ParticleSystem branchPrefab;

		[Tooltip("The length of time in seconds each branch will grow.")]
		public float branchGrowthTime = 5.0f;

		[Tooltip("The time interval at which branches will split from other branches.")]
		public float branchSplitTime = 2.4f;

		[Tooltip("The total number of branches allowed for the effect.")]
		public int totalBranches = 5;

		[Tooltip("The World space orientation of the branches.")]
		public Vector3 branchOrientation = Vector3.zero;

		[Tooltip("Whether or not to enable the noise module for branches.")]
		public NoiseMode branchNoise = NoiseMode.off;

		[Tooltip("ParticleSystem prefab to use for the leaves.")]
		public ParticleSystem leafPrefab;

		[Tooltip("The length of time in seconds each leaf will grow.")]
		public float leafGrowthTime = 5.0f;

		[Tooltip("The World space orientation of the leaves.")]
		public Vector3 leafOrientation = Vector3.zero;

		[Tooltip("Whether or not to enable the noise module for leaves.")]
		public NoiseMode leafNoise = NoiseMode.off;

		/* ------------------------------------------------------------------------------------------------------*/

		private int branchCount = 0;

		// Particle system components for the spawned object.
		private ParticleEventDispatcher spawnEventDispatch;
		private ParticleSystem.NoiseModule spawnPartNoise;

		// Particle system trails component.
		private ParticleSystem.TrailModule trails;
		private Material trailsMat;

		private ParticleSystem.NoiseModule noise;

		// Particle system color over lifetime component.
		private ParticleSystem.ColorOverLifetimeModule partColor;

		private TreePerParticleData partData;
	
		private ParticleSystem.Particle workParticle;

		public void Start () {

			// Spawn the trunk of the tree.
			// Setup trunk related data to store in the particle event dispatcher.
			partData = new TreePerParticleData();
			partData.treePart = TreePerParticleData.TreePart.trunk;

			// Create a trunk for the tree.
			if (space == ParticleSystemSimulationSpace.Local) {
				this.SpawnEffect(trunkPrefab, 
					this.transform.TransformPoint(this.transform.position),
					trunkOrientation,
					partData,
					trunkGrowthTime,
					trunkSplitTime,
					trunkNoise);
			} else {
				this.SpawnEffect(trunkPrefab, 
					this.transform.position,
					trunkOrientation,
					partData,
					trunkGrowthTime,
					trunkSplitTime,
					trunkNoise);
			}
		}


		/* ------------------------------------------------------------------------------------------------------
			-- SpawnEffect --
			
			This function spawns a new particle effect system each time it's called.
		   ------------------------------------------------------------------------------------------------------- */
		private void SpawnEffect(ParticleSystem effectPrefab,
			Vector3 position,
			Vector3 orientation, 
			TreePerParticleData partData, 
			float growthTime,
			float splitTime,
			NoiseMode noiseMode) {

			//print("ParticleTreeEffect - SpawnEffect called... effectPrefab name="
			//	+ effectPrefab.name);

			// Instantiate the particle effect prefab.
			ParticleSystem effectObject = Instantiate(effectPrefab,	position, Quaternion.identity);

			// Parent the new effect to this script's transform.  
			effectObject.transform.parent = this.transform;

			// Set the new effect rotation to the specified value.
			effectObject.transform.Rotate(orientation, Space.World);

			// Get refs to the newly spawned particle system components.
			spawnEventDispatch = effectObject.GetComponent<ParticleEventDispatcher>();
			spawnPartNoise = effectObject.noise;

			// Upgrade the noise module state of the spawned system as requested.
			if (noiseMode == NoiseMode.off) {
				spawnPartNoise.enabled = false;
			} else if (noiseMode == NoiseMode.on) {
				spawnPartNoise.enabled = true;
			} else if (noiseMode == NoiseMode.random) {
				if (Random.Range(0, 2) == 0) {
					spawnPartNoise.enabled = false;
				} else {
					spawnPartNoise.enabled = true;
				}
			} 

			// Add event triggers to the spawned system.
			spawnEventDispatch.AddGlobalTimeLivedOneShot(0.1f, growthTime, this.StopGrowth, 
				"StopGrowth", false);
			spawnEventDispatch.AddGlobalTimeLivedRepeatByIncrement(0.1f, splitTime,
				splitTime, 0, this.SplitBranch, "SplitBranch", false);

			// Each particle in the spawned system is the same part of the tree.
			// By setting the default data here each particle will get the desired
			// client data when it is emitted.
			spawnEventDispatch.SetDefaultClientData(partData);

			branchCount++;

		}
			
		// Event handler. Stops trunk/branch/leaf growth and for branches spawns a leaf.
		public void StopGrowth(ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

            //print("StopGrowth: called for " + eventInfo.dispatcher.gameObject.name);

			// Set the particle velocity to zero.
			workParticle = eventInfo.particles[eventInfo.index];
			workParticle.velocity = Vector3.zero;
			eventInfo.particles[eventInfo.index] = workParticle;

			// Stop dispatch for this particle.
			eventInfo.dispatcher.SetEventDispatch(eventInfo.particleID, false);

			// If we're done with all the particles for this effect, turn off the noise
			// to stop undesired wandering.
			if (eventInfo.dispatcher.GetNumParticlesDispatchEnabled() == 0) {
				
				noise = eventInfo.particleSystem.noise;
				noise.enabled = false;
			}

			// If it's a branch, spawn a leaf effect at the end of it.
			//partData = eventInfo.dispatcher.GetClientData(eventInfo.particleID) as TreePerParticleData;
            partData = eventInfo.clientData as TreePerParticleData;
            if (partData.treePart == TreePerParticleData.TreePart.branch) {
				partData = new TreePerParticleData();
				partData.treePart = TreePerParticleData.TreePart.leaf;

				// Spawn a leaf effect at the location of the event particle.
				if (eventInfo.particleSystem.main.simulationSpace == ParticleSystemSimulationSpace.Local) {
					this.SpawnEffect(leafPrefab, 
						eventInfo.particleSystem.transform.TransformPoint(eventInfo.particle.position),
						leafOrientation,
						partData,
						leafGrowthTime,
						0,
						leafNoise);
				} else {
					this.SpawnEffect(leafPrefab, 
						eventInfo.particle.position,
						leafOrientation,
						partData,
						leafGrowthTime,
						0,
						leafNoise);
				}
			}
		}

		public void SplitBranch(ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

            //print("SplitBranch: called for " + eventInfo.dispatcher.gameObject.name);

            if (branchCount > totalBranches) {
				return;
			}

			// Setup branch related data to store in the particle event dispatcher.
			partData = new TreePerParticleData();
			partData.treePart = TreePerParticleData.TreePart.branch;

			// Spawn a branch effect at the location of the event particle.
			if (eventInfo.particleSystem.main.simulationSpace == ParticleSystemSimulationSpace.Local) {
				this.SpawnEffect(branchPrefab, 
					eventInfo.particleSystem.transform.TransformPoint(eventInfo.particle.position),
					branchOrientation,
					partData,
					branchGrowthTime,
					branchSplitTime,
					branchNoise);
			} else {
				this.SpawnEffect(branchPrefab, 
					eventInfo.particle.position,
					branchOrientation,
					partData,
					branchGrowthTime,
					branchSplitTime,
					branchNoise);
			}
		}
	}
}
