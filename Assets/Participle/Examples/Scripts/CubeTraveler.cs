using UnityEngine; 
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;
using CogentWhir.Participle.Utilities;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- CubeTraveler --
		
		This script serves as an event handler for Participle particle events.

		At birth, particles are directed at random to one of the eight vertices of a cube.
		As particles arrive at each vertex, they are directed to travel to one of the three
		adjacent vertices, chosen at random.

		Place this script on a game object that has eight empty game objects as children, named
		"V (0)" -> "V (7)".

		Note that the vertex transforms have their positions converted into the coordinate
		system in use by the particle system.  In order to support rotating the cube, the particle
		system must be set to Local. 
	   ------------------------------------------------------------------------------------------------------ */

	public class CubeTraveler : MonoBehaviour { 

		[Tooltip("The side length of the cube.")]
		public float sideLength = 10;


		/* ------------------------------------------------------------------------------------------------------*/
	
		// Data we will store on a per particle basis using the particle event dispatcher.
		private class CubeTravelerData : ParticleInfoClientData {

			// The cubeVertices index for the particle's target.
			public int vertex;

			// The speed the particle is traveling.
			public float speed;
		}

		private ParticleSystem.Particle workParticle;

		//private List<Transform> cubeVertices;
		private Transform[] cubeVertices;

		private bool cubeInitialized = false;

		private int[,] vertexAdjacency = new int[,] 
		{
			{1,3,5},
			{0,2,6},
			{1,3,7},
			{0,2,4},
			{3,5,7},
			{0,4,6},
			{1,5,7},
			{2,4,6}
		};
		 
		public void Start() {

			cubeVertices = new Transform[8];
			cubeVertices[0] = TransformDeepChildExtension.FindDeepChild(this.transform, "V (0)");
			cubeVertices[1] = TransformDeepChildExtension.FindDeepChild(this.transform, "V (1)");
			cubeVertices[2] = TransformDeepChildExtension.FindDeepChild(this.transform, "V (2)");
			cubeVertices[3] = TransformDeepChildExtension.FindDeepChild(this.transform, "V (3)");
			cubeVertices[4] = TransformDeepChildExtension.FindDeepChild(this.transform, "V (4)");
			cubeVertices[5] = TransformDeepChildExtension.FindDeepChild(this.transform, "V (5)");
			cubeVertices[6] = TransformDeepChildExtension.FindDeepChild(this.transform, "V (6)");
			cubeVertices[7] = TransformDeepChildExtension.FindDeepChild(this.transform, "V (7)");

			if (cubeVertices.Length != 8) {
				Debug.LogWarning("CubeTraveler: " + this.name + " must have exactly eight Transform children."); 
				cubeInitialized = false;
				return;
			}

			// Position vertex transforms at corners of the cube.
			float cubeRadius = sideLength / 2.0f;
			Vector3 vertexPosition;
			vertexPosition = this.transform.position;
			vertexPosition.x -= cubeRadius;
			vertexPosition.y += cubeRadius;
			vertexPosition.z -= cubeRadius;
			cubeVertices[0].position = vertexPosition;
			vertexPosition = this.transform.position;
			vertexPosition.x -= cubeRadius;
			vertexPosition.y += cubeRadius;
			vertexPosition.z += cubeRadius;
			cubeVertices[1].position = vertexPosition;
			vertexPosition = this.transform.position;
			vertexPosition.x += cubeRadius;
			vertexPosition.y += cubeRadius;
			vertexPosition.z += cubeRadius;
			cubeVertices[2].position = vertexPosition;
			vertexPosition = this.transform.position;
			vertexPosition.x += cubeRadius;
			vertexPosition.y += cubeRadius;
			vertexPosition.z -= cubeRadius;
			cubeVertices[3].position = vertexPosition;
			vertexPosition = this.transform.position;
			vertexPosition.x += cubeRadius;
			vertexPosition.y -= cubeRadius;
			vertexPosition.z -= cubeRadius;
			cubeVertices[4].position = vertexPosition;
			vertexPosition = this.transform.position;
			vertexPosition.x -= cubeRadius;
			vertexPosition.y -= cubeRadius;
			vertexPosition.z -= cubeRadius;
			cubeVertices[5].position = vertexPosition;
			vertexPosition = this.transform.position;
			vertexPosition.x -= cubeRadius;
			vertexPosition.y -= cubeRadius;
			vertexPosition.z += cubeRadius;
			cubeVertices[6].position = vertexPosition;
			vertexPosition = this.transform.position;
			vertexPosition.x += cubeRadius;
			vertexPosition.y -= cubeRadius;
			vertexPosition.z += cubeRadius;
			cubeVertices[7].position = vertexPosition;

			cubeInitialized = true;
		}
			
		/* ------------------------------------------------------------------------------------------------------
			-- InitDestination --

			This method will be invoked for each particle when it is born.
		   ------------------------------------------------------------------------------------------------------- */
		public void InitDestination(ParticleEventDispatcher.ParticleBirthInfo eventInfo) {

			if (!cubeInitialized) {
				return;
			}

			// Choose the initial vertex destination.
			int dest = Random.Range(0, cubeVertices.Length);

			// Add DistanceTo vertex target trigger to stop the particle at its
			// initial destination vertex.
			eventInfo.dispatcher.AddParticleDistanceToOneShot(eventInfo.particleID,
				0.1f, 0, cubeVertices[dest], ArriveDestination, "Arrive Destination");

			// Set the particle moving towards its destination at its emitted speed.
			workParticle = eventInfo.particle;
			float speed = Vector3.Magnitude(workParticle.velocity);
			workParticle.velocity = Vector3.Normalize(
				ParticleHelper.WorldPositionToParticleSpace(eventInfo.particleSystem, cubeVertices[dest].position) - 
				eventInfo.particle.position);
			workParticle.velocity *= speed;
			eventInfo.particles[eventInfo.index] = workParticle;

			// Set the client data to contain the particle's destination vertex and speed.
			CubeTravelerData clientData = new CubeTravelerData();
			clientData.vertex = dest;
			clientData.speed = speed;
			eventInfo.dispatcher.SetClientData(eventInfo.particleID, clientData);

		}
			
		public void ArriveDestination(ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			// Get the client data for the particle.
			CubeTravelerData clientData = (CubeTravelerData)eventInfo.clientData;

			// Set the next destination for the particle.
			int dest = vertexAdjacency[clientData.vertex, Random.Range(0,3)];

			// Move the particle to be exactly at the vertex position.
			workParticle = eventInfo.particle;
			workParticle.position = ParticleHelper.WorldPositionToParticleSpace(eventInfo.particleSystem, 
				cubeVertices[clientData.vertex].position);

			// Set the particle moving towards its new destination.
			workParticle.velocity = Vector3.Normalize(
				ParticleHelper.WorldPositionToParticleSpace(eventInfo.particleSystem, cubeVertices[dest].position) 
				- ParticleHelper.WorldPositionToParticleSpace(eventInfo.particleSystem, cubeVertices[clientData.vertex].position));
			workParticle.velocity *= clientData.speed;
			eventInfo.particles[eventInfo.index] = workParticle;

			// Add DistanceTo vertex target trigger to stop the particle at its
			// next destination vertex.
			eventInfo.dispatcher.AddParticleDistanceToOneShot(eventInfo.particleID,
				0.1f, 0, cubeVertices[dest], ArriveDestination, "Arrive Destination");

			// Update the client data.
			clientData.vertex = dest;

			// We don't need this trigger anymore.  Remove it.
			eventInfo.dispatcher.RemoveParticleTrigger(eventInfo.particleID, eventInfo.uid);
		}
	}
}
