using UnityEngine; 
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_MakeShapes --
		
		This script serves as an event handler for Participle particle events.

		This script causes particles to travel along paths that describe regular polygons.

		Each particle in the system will have it velocity rotated by 'angle' degrees every N units 
		traveled, where N is a value between minSideLength and maxSideLength. Since we are using 
		individual particle triggers for this effect, each particle can have its own distinct side 
		length.
			
		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_MakeShapes : MonoBehaviour { 

		public enum Shapes {
			Line = 180,
			Triangle = 120,
			Square = 90,
			Pentagon = 72,
			Hexagon = 60,
			Octagon = 45,
			Nonagon = 40,
			Decagon = 36,
			Dodecagon = 30,
			Circle_Approx = 10
		}

		[Tooltip("The minimum distance traveled for the trigger to add.")]
		public float minSideLength = 1;

		[Tooltip("The maximum distance traveled for the trigger to add.")]
		public float maxSideLength = 20;

		[Tooltip("The shape path to draw.")]
		public Shapes shape = Shapes.Square;

		/* ------------------------------------------------------------------------------------------------------*/
	
		private float targetDistance;
		private ParticleSystem.Particle workParticle;
		private float angle;
		 

		private void Start() {
			
			angle = (float)shape;

		}

		/* ------------------------------------------------------------------------------------------------------
			-- AddTrigger --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void AddTrigger(ParticleEventDispatcher.ParticleBirthInfo eventInfo) {

            //print("AddTrigger called...");

			targetDistance = Random.Range(minSideLength, maxSideLength);

			eventInfo.dispatcher.AddParticleDistanceTraveledRepeatByIncrement(eventInfo.particleID,
				0.6f, targetDistance, targetDistance, 0, TurnPath, "Turn Path");

		}

		/* ------------------------------------------------------------------------------------------------------
			-- Turn Path --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void TurnPath(ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			workParticle = eventInfo.particles[eventInfo.index];
			workParticle.velocity = Quaternion.Euler(0, 0, angle) * workParticle.velocity;
			eventInfo.particles[eventInfo.index] = workParticle;

		}
	}
}
