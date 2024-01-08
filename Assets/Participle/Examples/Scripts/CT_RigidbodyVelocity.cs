using UnityEngine; 
using System;
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- CT_RigidbodySpeed --
		
		This script serves as a custom trigger for Participle particle events.

		Evaluate the speed of an attached rigidbody and trigger an event when the
		speed exceeds the specified threshold values.

		Place this script on the game object that also contains the rigidbody.
	   ------------------------------------------------------------------------------------------------------ */

	public class CT_RigidbodyVelocity : MonoBehaviour { 

		[Serializable]
		public struct TriggerValues {

			public float speed;
			public Color color;
		}

		

		[Tooltip("The threshold values that cause an event to trigger.")]
		public TriggerValues[] triggerSpeeds;


		/* ------------------------------------------------------------------------------------------------------*/

		// Data we will store on a per particle basis using the particle event dispatcher.
		private class ParticleData : ParticleInfoClientData {

			public Color speedColor;
			public int currentSpeedIndex;

		}

		private Rigidbody rigidBody;
		private ParticleSystem.Particle workParticle;
		private ParticleData workParticleData;

		//private int currentSpeedIndex;

		public void Awake() {

			rigidBody = this.GetComponent<Rigidbody>();
		}

		/* ------------------------------------------------------------------------------------------------------
			-- InitParticle --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void InitParticle(ParticleEventDispatcher.ParticleBirthInfo eventInfo) {

			workParticleData = new ParticleData();

			// Get the particle's color based on the rigidbody's current speed.
			Color particleColor = Color.black;
			int speedIndex = GetSpeedIndex();
			if (speedIndex >= 0) {
				particleColor = triggerSpeeds[speedIndex].color;
			}
			//print("speedIndex=" + speedIndex);

			// Set the particle color.
			workParticle = eventInfo.particles[eventInfo.index];
			workParticle.startColor = particleColor;
			eventInfo.particles[eventInfo.index] = workParticle;

			// Record state data with dispatcher.
			workParticleData.speedColor = particleColor;
			workParticleData.currentSpeedIndex = speedIndex;
			eventInfo.dispatcher.SetClientData(eventInfo.particleID, workParticleData);
				
		}

		/* ------------------------------------------------------------------------------------------------------
			-- EvaluateTrigger --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void EvaluateTrigger(ParticleEventDispatcher.CustomTriggerInfo triggerInfo) {

			triggerInfo.doTrigger = false;
			workParticleData = triggerInfo.dispatcher.GetClientData(triggerInfo.particleID) as ParticleData;

			// Determine if we need to activate the trigger.
			int speedIndex = GetSpeedIndex();
			if (workParticleData.currentSpeedIndex != speedIndex) {
				// Speed has changed range.  Need to activate trigger.
				triggerInfo.doTrigger = true;

				if (speedIndex >= 0) {
					// Store new speed color so event handler can access it.
					workParticleData.speedColor = triggerSpeeds[speedIndex].color;
				} else {
					workParticleData.speedColor = Color.white;
				}
				workParticleData.currentSpeedIndex = speedIndex;
			}
		}

		/* ------------------------------------------------------------------------------------------------------
			-- EH_SetColor --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void EH_SetColor(ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			// Get the client particle data for this particle from the dispatcher.
			workParticleData = eventInfo.dispatcher.GetClientData(eventInfo.particleID) as ParticleData;

			// Set the event particle's color.
			workParticle = eventInfo.particles[eventInfo.index];
			workParticle.startColor = workParticleData.speedColor;
			//print("EH_SetColor called... speedColor=" + workParticleData.speedColor);
			eventInfo.particles[eventInfo.index] = workParticle;
		}

		/* ------------------------------------------------------------------------------------------------------
			-- GetSpeedIndex --
			
		   ------------------------------------------------------------------------------------------------------- */
		public int GetSpeedIndex() {

			// Get the current index into the speed threshold array based on the 
			// rigidbody's current speed.
			float bodySpeed = Vector3.Magnitude(rigidBody.velocity);
			int speedIndex = -1;
			for (int i = 0; i < triggerSpeeds.Length; i++) {
				if (bodySpeed > triggerSpeeds[i].speed) {
					if (i < triggerSpeeds.Length - 1) {
						if (bodySpeed < triggerSpeeds[i+1].speed) {
							// Found the threshold we want.
							speedIndex = i;
							break;
						}
					} else {
						// We're at the end of the thresholds.
						// This is the one we want.
						speedIndex = i;
					}
				}
			}
			return speedIndex;	
		}
	}
}
