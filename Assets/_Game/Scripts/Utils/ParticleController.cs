using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Utils
{
	
	public class ParticleController : MonoBehaviour
	{
		public ParticleSystem particleSystem;
		public float lifeTime;

		private float _timeAnimate;

		public ParticleSystem ParticleSystem
		{
			get{
				if (particleSystem == null)
				{
					particleSystem = GetComponentInChildren<ParticleSystem>();
				}

				return particleSystem;
			}
		}
		public void SetDurationAnimate(float time)
		{
			_timeAnimate = time;
		}

		public void ChangeStartSpeed(float targetSpeed)
		{
			StartCoroutine(ChangeStartSpeedOverTime(targetSpeed,_timeAnimate));
		}
		
		
		IEnumerator ChangeStartSpeedOverTime(float startSpeed, float duration)
		{
			var mainModule = ParticleSystem.main;
			float initialSpeed = mainModule.startSpeed.constant;
			float timer = 0;

			while (timer < duration)
			{
				float progress = timer / duration;

				// Linear interpolation between initialSpeed and startSpeed, based on progress
				float adjustedSpeed = Mathf.Lerp(initialSpeed, startSpeed, progress);
				mainModule.startSpeed = adjustedSpeed;

				timer += Time.deltaTime;
				yield return null;
			}
        
			mainModule.startSpeed = startSpeed;
		}

		public void UpdateLifeTime()
		{
			var mainPs = ParticleSystem;
			var rateChange = lifeTime / mainPs.main.startLifetime.constant;
			// Get all child Particle Systems
			ParticleSystem[] particleSystems = GetComponentsInChildren<ParticleSystem>();

			// Iterate through each Particle System
			foreach (var system in particleSystems)
			{
				// Get the main module of the Particle System
				ParticleSystem.MainModule main = system.main;

				// Update its lifetime value
				main.startLifetime = main.startLifetime.constant * rateChange ;
			}
		}
	}
	
}