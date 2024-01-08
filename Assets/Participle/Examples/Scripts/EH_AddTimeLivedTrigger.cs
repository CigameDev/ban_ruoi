using UnityEngine; 
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_AddTimeLivedTrigger --
		
		This script serves as an event handler for Participle particle events.

		Adds a generated time lived trigger the event particle.

		Place this script on the game object that also contains the particle event dispatcher.

		NOTE: This script uses a "hack" to enable the event handler method to be shown
		in the editor.  That is, it presents a Unity event, but we are actually just going to use
		the first specified method (index 0) in the listener array to setup our trigger event.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_AddTimeLivedTrigger : MonoBehaviour { 

		[Tooltip("The minimum time for the time lived trigger to add.")]
		public float minTimeLived = 1;

		[Tooltip("The maximum time for the time lived trigger to add.")]
		public float maxTimeLived = 20;

		[System.Serializable]
		public class EventHandler : UnityEvent<ParticleEventDispatcher.ParticleConditionalInfo> {}

		public EventHandler handler;

		/* ------------------------------------------------------------------------------------------------------*/
	
		System.Type[] handlerArgTypes;
		private UnityAction<ParticleEventDispatcher.ParticleConditionalInfo> handlerMethod;

		private float targetTime;
		 

		public void Start() {


			// Reflection hackiness to get event handler from event listener list.
			handlerArgTypes = new System.Type[1];
			handlerArgTypes[0] = typeof(ParticleEventDispatcher.ParticleConditionalInfo);

			handlerMethod = 
				(UnityAction<ParticleEventDispatcher.ParticleConditionalInfo>)System.Delegate.CreateDelegate(
					typeof(UnityAction<ParticleEventDispatcher.ParticleConditionalInfo>),
					handler.GetPersistentTarget(0),
					handler.GetPersistentMethodName(0));

			//print("handlerArgTypes=" + handlerArgTypes.ToString());
			//print("handlerArgTypes[0]=" + handlerArgTypes[0].ToString());
			//print("handler target 0 =" + handler.GetPersistentTarget(0).name);
			//print("handler method 0 =" + handler.GetPersistentMethodName(0));

		}
			
		/* ------------------------------------------------------------------------------------------------------
			-- AddTrigger --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void AddTrigger(ParticleEventDispatcher.ParticleBirthInfo eventInfo) {

			targetTime = Random.Range(minTimeLived, maxTimeLived);

			eventInfo.dispatcher.AddParticleTimeLivedOneShot(eventInfo.particleID,
				0.1f, targetTime, handlerMethod , "Bend Particle Velocity");

		}
	}
}
