using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using CogentWhir.Participle;
using CogentWhir.Participle.Utilities;

namespace CogentWhir.Participle.Examples {

    /* -----------------------------------------------------------------------------------------------------
		-- EH_SineWaves --
		
		This script serves as an event handler for Participle particle events.

		Causes particles to travel in sinusoidal waves. The spawn position (origin) of the particle
		and its initial velocity vector determine the direction in which the wave will propagate.
		The initial particle speed is used to set the propagation rate of the wave.
		Intended for use specifically with Frame events.

		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

    public class EH_SineWaves : MonoBehaviour {

        [Tooltip("The minimum amplitude chosen for a wave.")]
        public float minAmplitude = 1;

        [Tooltip("The maximum amplitude chosen for a wave.")]
        public float maxAmplitude = 1;

        [Tooltip("The minimum frequency chosen for a wave.")]
        public float minFrequency = 1;

        [Tooltip("The maximum frequency chosen for a wave.")]
        public float maxFrequency = 1;

        [Tooltip("The minimum phase chosen for a wave.")]
        public float minPhase = 0;

        [Tooltip("The maximum phase chosen for a wave.")]
        public float maxPhase = 0;

        //public ParticleSystem deathMark;

        /* ------------------------------------------------------------------------------------------------------*/

        // Data we will store on a per particle basis using the particle event dispatcher.
        private class WaveData : ParticleInfoClientData {

            public Vector3 origin;
            public Quaternion rotation;
            public float speed;

            public float amplitude;
            public float frequency;
            public float phase;

            public int getWavePosCounter;

            public int waveID;

        }

        //private WaveData workWaveData;
        private ParticleSystem.Particle workParticle;
        private Vector3 workPosition;

        private float TwoPi = 2 * Mathf.PI;

        private int waveID = 0;


        /* ------------------------------------------------------------------------------------------------------
			-- InitWave --

			This method will be invoked for each particle when it is born.
		   ------------------------------------------------------------------------------------------------------- */
        public void InitWave(ParticleEventDispatcher.ParticleBirthInfo eventInfo) {


            WaveData waveData = new WaveData();

            // Get the initial speed of the particle.
            waveData.speed = Vector3.Magnitude(eventInfo.particle.velocity);

            // Get the spawn location to be the origin of the wave.
            waveData.origin = eventInfo.particle.position;

            // Get the rotation for the wave. 
            waveData.rotation.SetFromToRotation(Vector3.right, Vector3.Normalize(eventInfo.particle.velocity));

            // Choose an amplitude, frequency and phase for the wave.
            waveData.amplitude = Random.Range(minAmplitude, maxAmplitude);
            waveData.frequency = Random.Range(minFrequency, maxFrequency);
            waveData.phase = Random.Range(minPhase, maxPhase);

            //waveData.getWavePosCounter = 0;
            waveData.waveID = waveID;
            waveID++;

            // Put the particle on the wave so it doesn't "jump".
            workParticle = eventInfo.particles[eventInfo.index];
            workParticle.position = GetWavePosition(0, waveData, eventInfo.particleID);

            // Set the velocity to zero now that we've processed it. 
            // We'll be updating position manually every frame.
            workParticle.velocity = Vector3.zero;
            eventInfo.particles[eventInfo.index] = workParticle;

            // Record wave data with dispatcher.
            eventInfo.dispatcher.SetClientData(eventInfo.particleID, waveData);

            //print("time lived=" + eventInfo.dispatcher.GetTimeLived(eventInfo.particleID));
           // if (waveData.getWavePosCounter == 0 || waveData.getWavePosCounter == 1) {
           //     print("InitWave - waveID=" + waveData.waveID + " particle ID=" + eventInfo.particleID + " origin x=" + waveData.origin.x + " time lived=" 
           //         + eventInfo.dispatcher.GetTimeLived(eventInfo.particleID) + " work pos x=" + workPosition.x + " getWavePosCounter=" + waveData.getWavePosCounter);
           // }
        }

        /* ------------------------------------------------------------------------------------------------------
			-- EndWave --

			This method will be invoked for each particle when it dies.
		   ------------------------------------------------------------------------------------------------------- */
        /*
        public void EndWave(ParticleEventDispatcher.ParticleDeathInfo eventInfo) {


            WaveData waveData = eventInfo.dispatcher.GetClientData(eventInfo.particleID) as WaveData;

            ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams();
            emitParams.position = eventInfo.particle.position;
            deathMark.Emit(emitParams, 1);

        }
        */


        /* ------------------------------------------------------------------------------------------------------
            -- SetPosition --

           ------------------------------------------------------------------------------------------------------- */
        public void SetPosition(ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

            // Equation of sine wave.
            //
            // y = amplitude * sin(TwoPi * frequency * time + phase)

            //print("SetPosition: particleID=" + eventInfo.particleID);

            // Get the wave data for this particle from the dispatcher.
            WaveData waveData = eventInfo.dispatcher.GetClientData(eventInfo.particleID) as WaveData;

            // Set the event particle's position.
            workParticle = eventInfo.particles[eventInfo.index];
            workPosition = GetWavePosition(eventInfo.dispatcher.GetTimeLived(eventInfo.particleID),
                waveData, eventInfo.particleID);
            workParticle.position = workPosition;
            eventInfo.particles[eventInfo.index] = workParticle;
        }


        private Vector3 GetWavePosition(float timeLived, WaveData waveData, uint particleID) {

            // Compute the current position on the sine wave. This wave originates at the particle's
            // spawn point and travels in the positive X direction.
            workPosition.x = waveData.origin.x + timeLived * waveData.speed;
            workPosition.y = waveData.origin.y + waveData.amplitude
                * Mathf.Sin(TwoPi * waveData.frequency * timeLived
                    * waveData.speed + waveData.phase);
            workPosition.z = 0;

            // Now rotate the position to account for the actual direction of travel of the wave,
            // as determined by the particle's initial velocity vector.
            Vector3 dir = workPosition - waveData.origin;   // get direction vector 
            dir = waveData.rotation * dir;                  // rotate it
            workPosition = dir + waveData.origin; 			// calculate rotated point

            //if (waveData.getWavePosCounter == 0 || waveData.getWavePosCounter == 1 || waveData.getWavePosCounter == 2) {
            //    print("waveID=" + waveData.waveID + " particle ID=" + particleID + " origin x=" + waveData.origin.x + " time lived=" + timeLived 
            //        + " work pos x=" + workPosition.x + " getWavePosCounter=" + waveData.getWavePosCounter);
            //}

            waveData.getWavePosCounter++;

            return workPosition;
        }
    }
}
