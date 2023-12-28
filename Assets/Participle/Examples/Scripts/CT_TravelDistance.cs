using System.Collections;
using System.Collections.Generic;
using CogentWhir.Participle;
using UnityEngine;

public class CT_TravelDistance : MonoBehaviour
{
		public class ParticleData : ParticleInfoClientData
		{
			public Vector3 spawnPos;
		}

	    private ParticleData workParticleData;

	    public float distanceCheck;
		/* ------------------------------------------------------------------------------------------------------
			-- InitParticle --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void InitParticle(ParticleEventDispatcher.ParticleBirthInfo eventInfo) {

			workParticleData = new ParticleData();

			workParticleData.spawnPos = eventInfo.particles[eventInfo.index].position;
			eventInfo.dispatcher.SetClientData(eventInfo.particleID, workParticleData);
				
		}

		/* ------------------------------------------------------------------------------------------------------
			-- EvaluateTrigger --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void EvaluateTrigger(ParticleEventDispatcher.CustomTriggerInfo triggerInfo) {

			triggerInfo.doTrigger = false;
			workParticleData = triggerInfo.dispatcher.GetClientData(triggerInfo.particleID) as ParticleData;

			if (Vector3.Distance(triggerInfo.particles[triggerInfo.index].position, workParticleData.spawnPos) >
			    distanceCheck)
			{
				triggerInfo.doTrigger = true;
			}
		}

}
