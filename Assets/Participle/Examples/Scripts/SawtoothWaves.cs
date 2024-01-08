using UnityEngine; 
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- SawtoothWaves --
		
		This script serves as an event handler for Participle particle events.

		Adds a generated time lived trigger the event particle.

		Place this script on the game object that also contains the particle event dispatcher.

		NOTE: This script uses a "hack" to enable the event handler method to be shown
		in the editor.  That is, it presents a Unity event, but we are actually just going to use
		the first specified method (index 0) in the listener array to setup our trigger event.
	   ------------------------------------------------------------------------------------------------------ */

	public class SawtoothWaves : MonoBehaviour { 

		[Tooltip("Whether or not to vary rise/fall/level time per wave cycle.")]
		public bool varyShapeInWave = false;

		[Tooltip("The minimum time spent with the wave quiesced.")]
		public float minLevelTime = 1;

		[Tooltip("The maximum time spent with the wave quiesced.")]
		public float maxLevelTime = 5;

		[Tooltip("The minimum time spent on a rising wave edge.")]
		public float minRiseTime = 1;

		[Tooltip("The maximum time spent on a rising wave edge.")]
		public float maxRiseTime = 5;

		[Tooltip("The minimum time spent on a falling wave edge.")]
		public float minFallTime = 1;

		[Tooltip("The maximum time spent on a falling wave edge.")]
		public float maxFallTime = 5;

		[Tooltip("The minimum angle of a wave edge.")]
		public float minEdgeAngle = 1;

		[Tooltip("The maximum angle of a wave edge.")]
		public float maxEdgeAngle = 5;


		/* ------------------------------------------------------------------------------------------------------*/
	
		// Data we will store on a per particle basis using the particle event dispatcher.
		private class WaveData : ParticleInfoClientData {

			// Specifies the state of the wave. 
			public enum WaveState {
				level,
				rise,
				fall
			}

			public Vector3 initialVelocity;

			// State the next trigger will cause.
			public WaveState state;

			public float levelTime;
			public float riseTime;
			public float fallTime;
		}


		private float targetTime;

		private WaveData workWaveData;
		private ParticleSystem.Particle workParticle;
		 
		public void Start() {


		}
			
		/* ------------------------------------------------------------------------------------------------------
			-- InitWave --

			This method will be invoked for each particle when it is born.
		   ------------------------------------------------------------------------------------------------------- */
		public void InitWave(ParticleEventDispatcher.ParticleBirthInfo eventInfo) {

			// Record the initial velocity of the particle and wave state.
			workWaveData = new WaveData();
			workWaveData.initialVelocity = eventInfo.particle.velocity;
			workWaveData.state = WaveData.WaveState.rise;

			GenerateNextWaveCycle(workWaveData);

			// Record state data with dispatcher.
			eventInfo.dispatcher.SetClientData(eventInfo.particleID, workWaveData);

			// Add trigger for wave rise.
			eventInfo.dispatcher.AddParticleTimeLivedOneShot(eventInfo.particleID,
				0.1f, workWaveData.levelTime, DoWaveStateChange, "Wave Rise");

		}

		private void GenerateNextWaveCycle(WaveData waveData) {

			waveData.levelTime = Random.Range(minLevelTime, maxLevelTime);
			waveData.riseTime = Random.Range(minRiseTime, maxRiseTime);
			waveData.fallTime = Random.Range(minFallTime, maxFallTime);

		}

		public void DoWaveStateChange(ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			float newAngle;

			// Get the wave data from the dispatcher.
			workWaveData = eventInfo.dispatcher.GetClientData(eventInfo.particleID) as WaveData;

			switch (workWaveData.state) {
			case WaveData.WaveState.level:

				// Cause wave to level out.
				workParticle = eventInfo.particles[eventInfo.index];
				workParticle.velocity = workWaveData.initialVelocity;
				eventInfo.particles[eventInfo.index] = workParticle;


				// Set up trigger for rising wave edge. 
				eventInfo.dispatcher.AddParticleTimeLivedOneShot(eventInfo.particleID, 0.1f, 
					eventInfo.dispatcher.GetTimeLived(eventInfo.particleID) + workWaveData.levelTime, 
					DoWaveStateChange, "Wave Rise");

				workWaveData.state = WaveData.WaveState.rise;

				break;

			case WaveData.WaveState.rise:

				// Cause rising wave edge.
				newAngle = Random.Range(minEdgeAngle, maxEdgeAngle);
				workParticle = eventInfo.particles[eventInfo.index];
				workParticle.velocity = Quaternion.Euler(0, 0, newAngle) * workWaveData.initialVelocity;
				eventInfo.particles[eventInfo.index] = workParticle;

				// Setup trigger for falling wave. 
				eventInfo.dispatcher.AddParticleTimeLivedOneShot(eventInfo.particleID, 0.1f,
					eventInfo.dispatcher.GetTimeLived(eventInfo.particleID) + workWaveData.riseTime,
					DoWaveStateChange, "Wave Fall");

				workWaveData.state = WaveData.WaveState.fall;

				break;

			case WaveData.WaveState.fall:

				// Cause falling edge.
				newAngle = Random.Range(minEdgeAngle, maxEdgeAngle);
				workParticle = eventInfo.particles[eventInfo.index];
				workParticle.velocity = Quaternion.Euler(0, 0, -newAngle) * workWaveData.initialVelocity;
				eventInfo.particles[eventInfo.index] = workParticle;

				// Generate new cycle.
				if (varyShapeInWave) {
					GenerateNextWaveCycle(workWaveData);
				}

				// Setup trigger for level wave. 
				eventInfo.dispatcher.AddParticleTimeLivedOneShot(eventInfo.particleID, 0.1f, 
					eventInfo.dispatcher.GetTimeLived(eventInfo.particleID) + workWaveData.riseTime, 
					DoWaveStateChange, "Wave Level");

				workWaveData.state = WaveData.WaveState.level;
				break;
			}
				
			// We don't need this trigger anymore.  Remove it.
			eventInfo.dispatcher.RemoveParticleTrigger(eventInfo.particleID, eventInfo.uid);
		}
	}
}
