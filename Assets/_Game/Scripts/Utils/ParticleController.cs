using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Utils
{
	
	public class ParticleController : MonoBehaviour
	{
		public ParticleSystem particleSystem;


		private float _timeAnimate;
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
			var mainModule = particleSystem.main;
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
	}
	
}