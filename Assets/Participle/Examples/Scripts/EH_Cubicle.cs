using UnityEngine;
using System.Collections; 
using System.Collections.Generic;
using CogentWhir.Participle;
using CogentWhir.Participle.Utilities;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- EH_Cubicle --
		
		This script serves as an event handler for Participle particle events.

		Displays a cube comprised of particles with support for configuring the number of 
		particles in the cube, the size of the cube, and a selection of movement patterns
		for particles within the cube.

		This example has not been optimized for performance.  
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_Cubicle : MonoBehaviour { 

		public enum MoveType {
			Cycle = 0,
			Adjacent = 1,
			Opposite = 2,
			Offset = 3,
			Random = 4,
			InOut = 5
		}

		[Tooltip("The number of particles that comprise each side of the cube. The total number of particles will be this number cubed.")]
		public int particleSideLength = 5;

		[Tooltip("The separation distance between particles in the cube.")]
		public float spacing = 1;

		[Tooltip("The color of particles across the cube. Only applies for materials using particle shaders.")]
		public Gradient cubeColor;

		[Tooltip("The movement pattern for particles in the effect. The 'Cycle' setting alternates amongst the other patterns.")]
		public MoveType moveSetting = MoveType.Opposite;

		[Tooltip("Used only with the 'Offset' movement pattern. Each particle will exchange positions with another particle at this offset from its own location in the points array.")]
		public int moveOffset = 5;

		[Tooltip("Used only with the 'InOut' movement pattern. The distance particles will move.")]
		public float inOutDistance = 1.0f;

		[Tooltip("The speed of the movement effect.")]
		public float moveSpeed = 1.0f;

		[Tooltip("A curve that controls the easing of movement between the start and end positions.")]
		public AnimationCurve tweenCurve;

		/* ------------------------------------------------------------------------------------------------------*/

		private ParticleSystem.Particle workParticle;

		// Contains the index into the points array for the next particle to 
		// be placed. Will loop back to the beginning when we reach the final point.
		private int placeIndex;

		// We'll construct a solid figure comprised of points. 
		// Each point will have a position and a color.
		private struct PointData {
			public Vector3 position;
			public Color color;
		}

		// The collection of points that comprise the figure.
		private PointData[] points;

		// Total number of points in the figure.
		private int numPoints;

		// Data we will store on a per particle basis using the particle event dispatcher.
		private class ParticleData : ParticleInfoClientData {
			public float moveStartTime;
			public Vector3 moveStartPosition;
			public Vector3 moveTargetPosition;
			public Vector3 moveTargetVector;
			public int pointIndex;
			public int inOutState;
		}

		// When the move type is Random, this list will contain a set of shuffled
		// indexes into the points array that specifies the destination for each particle.
		private List<int> randomIndexes;

		private MoveType movePattern;

		private void Start() {

			numPoints = particleSideLength * particleSideLength * particleSideLength;

			// Allocate our points array.
			// We need particleSideLength ^ 3 points for the cube.
			points = new PointData[numPoints];

			// Create the set of cube points.
			// The positions are in local space.
			int pointIndex = 0;
			float xPos, yPos, zPos;
			float extentsBound = particleSideLength * spacing / 2;
			xPos = -extentsBound;
			for (int x = 0; x < particleSideLength; x++) {
				yPos  = -extentsBound;
				for (int y = 0; y < particleSideLength; y++) {
					zPos = -extentsBound;
					for (int z = 0; z < particleSideLength; z++) {
						points[pointIndex].position.x = xPos;
						points[pointIndex].position.y = yPos;
						points[pointIndex].position.z = zPos;
						//points[pointIndex].color = cubeColor.Evaluate((float)x/(float)particleSideLength);
						points[pointIndex].color = cubeColor.Evaluate((float)pointIndex/(float)(points.Length-1));
						//print("color=" + points[pointIndex].color);
						zPos += spacing;
						pointIndex++;
					}
					yPos += spacing;
				}
				xPos += spacing;
			}

			placeIndex = -1;

			// Init the internal movement pattern variable to equal the inspector setting.
			movePattern = moveSetting;

			// Create a shuffling of point indexes that we will use to swap the
			// locations of the particles for Random movement.
			if (movePattern == MoveType.Random || movePattern == MoveType.Cycle) {

				// Init the random indexes array.
				randomIndexes = new List<int>(numPoints);
				for (int i = 0; i < numPoints; i++) {
					randomIndexes.Add(i);
				}

				// Shuffle the random indexes list.
				ShuffleList(randomIndexes);

			} 
		}

		/* ------------------------------------------------------------------------------------------------------
			-- InitParticle --

			This method will be invoked for each particle when it is born.
		   ------------------------------------------------------------------------------------------------------- */
		public void InitParticle(ParticleEventDispatcher.ParticleBirthInfo eventInfo) {

			int pointIndex = GetPointIndex();
			PointData point = points[pointIndex];
			workParticle = eventInfo.particles[eventInfo.index];
			workParticle.position = point.position;
			workParticle.startColor = point.color;
			eventInfo.particles[eventInfo.index] = workParticle;

			// Create client data for this particle.
			// Init its move start/target position to its current position.
			ParticleData partData = new ParticleData();
			partData.moveStartPosition = partData.moveTargetPosition = workParticle.position;
			partData.moveTargetVector = Vector3.zero;
			partData.moveStartTime = Time.time;
			partData.pointIndex = pointIndex; 
			partData.inOutState = 1;
			eventInfo.dispatcher.SetClientData(eventInfo.particleID, partData);
		}

		/* ------------------------------------------------------------------------------------------------------
			-- StartMove --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void StartMove (ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			ParticleData partData = (ParticleData)eventInfo.clientData;
	
			if (eventInfo.index == 0 && moveSetting == MoveType.Cycle) {
				// InOut move needs two move phases to complete.
				if (movePattern != MoveType.InOut || partData.inOutState % 2 == 1) {
					movePattern++;
					if (movePattern > MoveType.InOut) {
						movePattern = MoveType.Adjacent;
					}
				}
			}
				

			// Set the event particle's client data to contain the new 
			// target position for this particle.
			if (movePattern == MoveType.Opposite) {
				partData.pointIndex = points.Length - 1 - partData.pointIndex;
				partData.moveTargetPosition = points[partData.pointIndex].position;
			} else if (movePattern == MoveType.Adjacent) {
				partData.pointIndex++;
				partData.pointIndex = partData.pointIndex % (points.Length);
				partData.moveTargetPosition = points[partData.pointIndex].position;
			} else if (movePattern == MoveType.Offset) {
				partData.pointIndex += moveOffset;
				partData.pointIndex = partData.pointIndex % (points.Length);
				partData.moveTargetPosition = points[partData.pointIndex].position;
			} else if (movePattern == MoveType.Random) {
				partData.pointIndex = randomIndexes[partData.pointIndex];
				partData.moveTargetPosition = points[partData.pointIndex].position;
			} else if (movePattern == MoveType.InOut) {
				// Always moving on radial line from center of cube.
				Vector3 radial = Vector3.Normalize(points[partData.pointIndex].position);
				if (partData.inOutState % 2 == 1) {
					// Move in.
					partData.moveTargetPosition = points[partData.pointIndex].position - inOutDistance * radial;
				} else {
					// Move out.
					partData.moveTargetPosition = points[partData.pointIndex].position + inOutDistance * radial;
				}
				partData.inOutState++;
			}
			//print("pointIndex=" + partData.pointIndex);
			partData.moveStartTime = Time.time;
			partData.moveStartPosition = eventInfo.particle.position;
			partData.moveTargetVector = partData.moveTargetPosition - partData.moveStartPosition;

		}

		/* ------------------------------------------------------------------------------------------------------
			-- Move --
			
		   ------------------------------------------------------------------------------------------------------- */
		public void Move(ParticleEventDispatcher.ParticleConditionalInfo eventInfo) {

			ParticleData partData = (ParticleData)eventInfo.clientData;

			workParticle = eventInfo.particles[eventInfo.index];
			//workParticle.position = Vector3.Lerp(workParticle.position, 
			//	partData.moveTargetPosition, Time.deltaTime * moveSpeed);
			//workParticle.position = Vector3.LerpUnclamped(workParticle.position, 
			//	partData.moveTargetPosition, tweenCurve.Evaluate((Time.time - partData.moveStartTime)
			//		* moveSpeed));
			workParticle.position = partData.moveStartPosition +
				tweenCurve.Evaluate((Time.time - partData.moveStartTime)
				* moveSpeed) * partData.moveTargetVector;
			eventInfo.particles[eventInfo.index] = workParticle;
		}
		

		// Get the index into the points array for the next particle to place.
		private int GetPointIndex() {

			placeIndex++;
			if (placeIndex == points.Length) {
				placeIndex = 0;
			}
			return placeIndex;
		}

		// Simple implementation of Fisher-Yates in-place shuffle.
		public void ShuffleList(List<int> list) {

			System.Random rng = new System.Random();

			for (int i = list.Count-1; i > 0; i--)
			{
				// Swap element "i" with a random earlier element (or itself)
				int swapIndex = rng.Next(i + 1);
				int tmp = list[i];
				list[i] = list[swapIndex];
				list[swapIndex] = tmp;
			}

		}
			
	}
}
