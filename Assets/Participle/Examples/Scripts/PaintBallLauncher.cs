using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using CogentWhir.Participle;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- PaintBallLauncher --
		
		This script causes a particle to be emitted whenever the left mouse button is pressed.

		Place this script on the game object that also contains the particle system from 
		which the particle should be emitted.
	   ------------------------------------------------------------------------------------------------------ */

	public class PaintBallLauncher : MonoBehaviour { 

		public Text uiMessageTextA;
		public Text uiMessageTextB;

		private ParticleSystem launchSystem;

		private bool isCompatible = true;

		public void Start() {

			launchSystem = this.GetComponent<ParticleSystem>();

			if (Application.isMobilePlatform) {
				isCompatible = false;
				uiMessageTextA.text = "THIS SCENE NOT COMPATIBLE WITH MOBILE PLATFORMS";
				uiMessageTextB.text = "";
			}
	
		}

		public void Update() {

			// Launch a paintball when the user clicks the left mouse button.
			// Assumes the main particle system is child of the camera and is 
			// not rotated relative to the camera.
			if (isCompatible && Input.GetMouseButtonDown(0)) {
				launchSystem.Emit(1);
			}
		}
	}
}
