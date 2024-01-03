using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace CogentWhir.Participle.Examples {

	public class FramerateMeter : MonoBehaviour {

		public bool showFramerate = true;
		public float updateInterval = 0.5f; // frequency of fps computation and update

		public Text textLabel;
		public Text textTarget;

		// Working variables to track the frames per second.
		private float fpsAccum = 0.0f; 		// time accumulated over the interval
		private int fpsFrames = 0; 			// Frames drawn over the interval
		private float fpsTimer = 0.0f;  	// Time remaining in current interval
		private float currentFPS;           // current calculated framerate

		// Use this for initialization
		void Start () {

			textLabel.enabled = textTarget.enabled = showFramerate;
			if (showFramerate) {
				textLabel.text = "FPS: ";
			}
		
		}
		
		// Update is called once per frame
		void Update () {

			if (showFramerate) {

				// Compute the frames per second.
				fpsTimer -= Time.deltaTime;
				fpsAccum += Time.timeScale/Time.deltaTime;
				fpsFrames++;
				
				// Interval ended - update GUI text and start new interval
				if (fpsTimer <= 0.0f)
				{
					// display two fractional digits (f2 format)
					currentFPS = fpsAccum/fpsFrames;
					textTarget.text = currentFPS.ToString("f2");

					fpsTimer = updateInterval;
					fpsAccum = 0.0f;
					fpsFrames = 0;
				}
			}
				
		}

		public void SetFramerateDisplay(bool show) {

			showFramerate = show;
			textLabel.enabled = showFramerate;
			textTarget.enabled = showFramerate;
		}
	}
}