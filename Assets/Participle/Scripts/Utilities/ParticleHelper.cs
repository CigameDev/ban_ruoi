/* ---------------------------------------------------------------------*/
/*!
@file 		ParticleHelper.cs
@author 	James Allen - Cogent Whir
@version 	1.0
@brief 		Helper functions for working with particle systems.

------------------------------------------------------------------------ */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CogentWhir.Participle.Utilities {

/// <summary>
/// This class provides helpful utility functions for working with particle systems.
/// </summary>
public static class ParticleHelper {

		/// <summary>
		/// Convert a position in particle system space to world space.
		/// </summary>
		/// <remarks>
		/// The position coordinates of particles must be interpreted with respect to the setting
		/// of the particle system's Simulation Space setting. This convenience function will account
		/// for that setting and return the world space coordinates of a position in the particle system space.
		/// </remarks>
		/// <param name='partSystem'>
		/// The particle system relative to which the conversion will be performed.
		/// </param>
		/// <param name='partPos'>
		/// The position in the particle system that will be converted.
		/// </param>
		/// <returns>
		/// The world space position.
		/// </returns>
		public static Vector3 ParticlePositionToWorldSpace(ParticleSystem partSystem, Vector3 partPos) {

			Vector3 worldPos = new Vector3();
			if (partSystem.main.simulationSpace == ParticleSystemSimulationSpace.Local) {
				worldPos = partSystem.transform.TransformPoint(partPos);
			} else if (partSystem.main.simulationSpace == ParticleSystemSimulationSpace.World) {
				worldPos = partPos;
			} else {
				worldPos = partSystem.main.customSimulationSpace.TransformPoint(partPos);
			}

			return worldPos;
		}

		/// <summary>
		/// Convert a position in world space to particle system space.
		/// </summary>
		/// <remarks>
		/// The position coordinates of particles must be interpreted with respect to the setting
		/// of the particle system's Simulation Space setting. This convenience function will account
		/// for that setting and return the particle system space coordinates of a position in 
		/// world space.
		/// </remarks>
		/// <param name='partSystem'>
		/// The particle system relative to which the conversion will be performed.
		/// </param>
		/// <param name='worldPos'>
		/// The position in world space that will be converted.
		/// </param>
		/// <returns>
		/// The particle system space position.
		/// </returns>
		public static Vector3 WorldPositionToParticleSpace(ParticleSystem partSystem, Vector3 worldPos) {

			Vector3 partPos = new Vector3();
			if (partSystem.main.simulationSpace == ParticleSystemSimulationSpace.Local) {
				partPos = partSystem.transform.InverseTransformPoint(worldPos);
			} else if (partSystem.main.simulationSpace == ParticleSystemSimulationSpace.World) {
				partPos = worldPos;
			} else {
				partPos = partSystem.main.customSimulationSpace.InverseTransformPoint(worldPos);
			}

			return partPos;
		}

		/// <summary>
		/// Convert a position in particle system space to local space.
		/// </summary>
		/// <remarks>
		/// The position coordinates of particles must be interpreted with respect to the setting
		/// of the particle system's Simulation Space setting. This convenience function will account
		/// for that setting and return the local space coordinates of a position in the particle system space.
		/// The local space will be that of the particle system transform.
		/// </remarks>
		/// <param name='partSystem'>
		/// The particle system relative to which the conversion will be performed.
		/// </param>
		/// <param name='partPos'>
		/// The position in the particle system that will be converted.
		/// </param>
		/// <returns>
		/// The local space position.
		/// </returns>
		public static Vector3 ParticlePositionToLocalSpace(ParticleSystem partSystem, Vector3 partPos) {

			Vector3 localPos = new Vector3();
			if (partSystem.main.simulationSpace == ParticleSystemSimulationSpace.Local) {
				localPos = partPos;
			} else if (partSystem.main.simulationSpace == ParticleSystemSimulationSpace.World) {
				localPos = partSystem.transform.InverseTransformPoint(partPos);
			} else {
				// Custom space - transform to world first, then to local.
				localPos = partSystem.main.customSimulationSpace.TransformPoint(partPos);
				localPos = partSystem.transform.InverseTransformPoint(localPos);
			}

			return localPos;
		}

		/// <summary>
		/// Convert a position in local space to particle system space.
		/// </summary>
		/// <remarks>
		/// The position coordinates of particles must be interpreted with respect to the setting
		/// of the particle system's Simulation Space setting. This convenience function will account
		/// for that setting and return the particle system space coordinates of a position in 
		/// local space. The local space will be that of the particle system transform.
		/// </remarks>
		/// <param name='partSystem'>
		/// The particle system relative to which the conversion will be performed.
		/// </param>
		/// <param name='localPos'>
		/// The position in local space that will be converted.
		/// </param>
		/// <returns>
		/// The particle system space position.
		/// </returns>
		public static Vector3 LocalPositionToParticleSpace(ParticleSystem partSystem, Vector3 localPos) {

			Vector3 partPos = new Vector3();
			if (partSystem.main.simulationSpace == ParticleSystemSimulationSpace.Local) {
				partPos = localPos;
			} else if (partSystem.main.simulationSpace == ParticleSystemSimulationSpace.World) {
				partPos = partSystem.transform.TransformPoint(localPos);
			} else {
				// Custom space - transform to world first, then to custom.
				partPos = partSystem.transform.TransformPoint(localPos);
				partPos = partSystem.main.customSimulationSpace.InverseTransformPoint(partPos);
			}

			return partPos;
		}

		/// <summary>
		/// Return a randomly determined sign, i.e. -1 or 1.
		/// </summary>
		/// <returns>
		/// A randomly determined sign value.
		/// </returns>
		public static int RandomSign() {
			int randomDirection = Random.Range(0, 2);
			if (randomDirection == 0) {
				return 1;
			} else {
				return -1;
			}
		}
		

	}
}
