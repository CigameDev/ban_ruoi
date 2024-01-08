using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using CogentWhir.Participle;
using CogentWhir.Participle.Utilities;

namespace CogentWhir.Participle.Examples
{

	/* -----------------------------------------------------------------------------------------------------
		-- EH_GameObjectAttachedToFollow --
		
		This script serves as an event handler for Participle particle events.

		Causes a prefab game object to be attached to each particle in the main particle system. 
		When a particle in the main system is born, the specified prefab is instantiated and
		attached to the particle. When a particle dies, the prefab game object is detached and
		destroyed. The attached prefab will follow the associated particle at a specified
		distance.

		Place this script on the game object that also contains the particle event dispatcher.
	   ------------------------------------------------------------------------------------------------------ */

	public class EH_GameObjectAttachedToFollow : MonoBehaviour
	{
		[Serializable]
		public struct FollowerAttachment {
			public GameObject prefab;
			public float followDistance;
			public float smoothing;
		}

		[Tooltip("The prefabs to be attached to a particle.")]
		public FollowerAttachment[] followers;

		[Tooltip("Whether or not the prefab will be kept aligned to the direction of travel.")]
		public bool alignToTravel = true;

		[Tooltip("A list of materials from which we will randomly choose a material for followers.")]
		public MaterialVat matVat;


		/* ------------------------------------------------------------------------------------------------------*/



		/* ------------------------------------------------------------------------------------------------------
			-- Birth --

			This method will be invoked for each particle when it is born.

            Causes the follower prefabs to be instantiated and attached to the particle. 
		   ------------------------------------------------------------------------------------------------------- */
		public void Birth(ParticleEventDispatcher.ParticleBirthInfo eventInfo)
		{

			Material mat = matVat.GetRandom();

			foreach (FollowerAttachment follower in followers) {
				
				GameObject go = Instantiate(follower.prefab);

				eventInfo.dispatcher.AddFollowerAttachment(eventInfo.particleID, go, follower.followDistance,
				                                           follower.smoothing, alignToTravel);

				// Set all follower game objects tagged with "RM" to have our randomly chosen mat.
				// Set all follower materials to be the same color as the particle.
				Renderer[] renderers;
				renderers = go.GetComponentsInChildren<Renderer>();
				PortableTag tagComp;
				foreach (Renderer rend in renderers) {
					tagComp = rend.gameObject.GetComponent<PortableTag>();
					if (tagComp != null && tagComp.tagName == "RM") {
						rend.material = mat;
					}
					rend.material.SetColor("_Color", eventInfo.particle.startColor);
				}

				// Set all follower particle systems to be the same color as the particle.
				ParticleSystem[] systems;
				systems = go.GetComponentsInChildren<ParticleSystem>();
				ParticleSystem.MainModule partMain;
				ParticleSystem.MinMaxGradient startColor;
				foreach (ParticleSystem system in systems) {
					partMain = system.main;
					startColor = partMain.startColor;
					startColor.color = eventInfo.particle.startColor;
					partMain.startColor = startColor;
				}
			}
		}

		/* ------------------------------------------------------------------------------------------------------
			-- Death --

			This method will be invoked for each particle when it dies.

            Causes any follower prefabs to be destroyed. 
		   ------------------------------------------------------------------------------------------------------- */
		public void Death(ParticleEventDispatcher.ParticleDeathInfo eventInfo)
		{
			GameObject[] gameObjects;
			gameObjects = eventInfo.dispatcher.GetAttachments(eventInfo.particleID);

			if (gameObjects != null) {
				// Tell the dispatcher to stop tracking these attachments.
				eventInfo.dispatcher.RemoveAllAttachments(eventInfo.particleID);

				// Destroy the game object attachments.  
				// Alternatively, if you are using pooling, return the game objects to the pool.
				foreach (GameObject go in gameObjects) {
					Destroy(go);
				}
			}
			gameObjects = null;
		}
	}
}
