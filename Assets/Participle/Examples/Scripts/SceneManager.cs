using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace CogentWhir.Participle.Examples {

	/* -----------------------------------------------------------------------------------------------------
		-- SceneManager --
		
		This script switches scenes for the app.  It is intended to reside on a game
		object that is never destroyed during scene switching.

	   ------------------------------------------------------------------------------------------------------ */

	public class SceneManager : MonoBehaviour {

		public float autoSceneDisplayTime = 60.0f;

		public bool doAutoSceneSwitching = false;

		public bool showSceneDebug = false;
		public StringBuilder debugString;
		public Text sceneTextTarget;
		public FramerateMeter sceneFPSMeter;

		public Text uiDebugButtonText;
		public Text uiAutoSwitchButtonText;

		public int debugSceneIndex = 0;

		private bool isSceneSwitcherReady = false;

		private bool doSceneSwitching = true;
		private int currentLevelIndex = 1;

		private bool sceneCleanupComplete = false;

		// The length of time to display the current scene.  
		// Comes from either the default scene display time specified on the scene
		// manager, or a specific time from the scene controller for current scene.
		private float sceneDisplayTime;

		void Awake () {

			debugString = new StringBuilder(2048);
		}

		// Use this for initialization
		void Start () {

			// Don't show a cursor.
			//Cursor.visible = false;

			// Lock framerate to screen refresh rate.
			QualitySettings.vSyncCount = 1;

			// Keep the scene manager object for all scenes.
			DontDestroyOnLoad(this.gameObject);

			// Set delegates for scene loaded/unloaded.
			UnityEngine.SceneManagement.SceneManager.sceneLoaded += SceneWasLoaded;
			UnityEngine.SceneManagement.SceneManager.sceneUnloaded += SceneWasUnloaded;

			// Set up debug.
			sceneTextTarget.enabled = showSceneDebug;

			// Set scene display time to default.
			sceneDisplayTime = autoSceneDisplayTime;

			// Setup UI buttons to match starting state.
			if (doAutoSceneSwitching) {
				uiAutoSwitchButtonText.text = "Pause Auto Scene Switching\nAlt-P";
			} else {
				uiAutoSwitchButtonText.text = "Resume Auto Scene Switching\nAlt-P";
			}
			if (showSceneDebug) {
				uiDebugButtonText.text = "Hide Debug\nAlt-D";
			} else {
				uiDebugButtonText.text = "Show Debug\nAlt-D";
			}
			sceneFPSMeter.SetFramerateDisplay(showSceneDebug);

			// Start the auto scene switcher.
			StartCoroutine(CR_AutoSceneSwitcher());

		}

		private void SceneWasLoaded(UnityEngine.SceneManagement.Scene scene, 
			UnityEngine.SceneManagement.LoadSceneMode sceneMode) {

			//print("SceneManager - scene LOADED delegate invoked for: " + scene.name); 

			if (!isSceneSwitcherReady) {
				// The scene switcher is not initialized yet.
				return;
			}

			UnityEngine.SceneManagement.Scene activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
			if (showSceneDebug) {
				debugString.Length = 0;
				debugString.Append("Scene: ");
				debugString.Append(activeScene.name);
				sceneTextTarget.text = debugString.ToString();
			}
			Debug.Log("\n-----------------------------------------------------------------------------");
			Debug.Log("SceneManager - SceneWasLoaded: LOADED SCENE " + activeScene.name);
			Debug.Log("\n-----------------------------------------------------------------------------");

		}

		private void SceneWasUnloaded(UnityEngine.SceneManagement.Scene scene) {

			// Currently, nothing to do here.

			//print("SceneManager - SceneWasUnloaded: Scene UNLOADED delegate invoked for: " + scene.name); 

		}

		private IEnumerator CR_AutoSceneSwitcher() {

			// Initialization done.  We can let OnLevelWasLoaded proceed.
			isSceneSwitcherReady = true;

			while (doSceneSwitching) {

				// Choose a scene to load and load it.  Note this causes the currently active scene
				// to be unloaded.
				int newLevelIndex = currentLevelIndex;
				if (debugSceneIndex <= 0) {
					int numAttempts = 0;

					// Loop until we get a new level index different than the current one.
					// numAttempts is a safety valve to make sure to handle the case where we
					// only have a single effect scene and to ensure we don't somehow (inexplicably)
					// get an infinite loop.
					while (newLevelIndex == currentLevelIndex && numAttempts < 10) {
						newLevelIndex = Random.Range(1, UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings);
						numAttempts++;
					}
				} else {
					// A debug scene has been selected.  Load it.
					newLevelIndex = debugSceneIndex;
				}

				// Before we load the next scene, we need to do some cleanup for the current scene.
				sceneCleanupComplete = false;
				StartCoroutine(SceneCleanupThenLoadNew(newLevelIndex));

				yield return new WaitUntil(() => sceneCleanupComplete == true);

				// If scene switching has been paused, wait here for it to be 
				// started again.
				do {
					yield return new WaitForSeconds(sceneDisplayTime);
				} while (!doAutoSceneSwitching);
			}
		}

		private IEnumerator SceneCleanupThenLoadNew(int newLevelIndex) {

			// Put any necessary scene cleanup here.
			// Sometimes scene cleanup may require running the main event loop,
			// so this method can be run as a coroutine.


			// Load the new scene.
			UnityEngine.SceneManagement.SceneManager.LoadScene(newLevelIndex);
			currentLevelIndex = newLevelIndex;

			// OK... we're done cleaning up the scene and the new scene is loaded.
			sceneCleanupComplete = true;

			yield return null;
		}
			
		public void Update() {

			// Keyboard input used for testing.
			// Alt-P  => toggle automatic scene changing on and off
			// Alt->  => switch to the next scene
			// Alt-<  => switch to the previous scene
			// Alt-Q  => exit
			// Alt-D  => debug

			if((Input.GetKey(KeyCode.RightAlt) || Input.GetKey(KeyCode.LeftAlt)) 
			   	&& Input.GetKeyDown(KeyCode.P)) {
				ToggleAutoSceneSwitching();
			}
			if ((Input.GetKey(KeyCode.RightAlt) || Input.GetKey(KeyCode.LeftAlt))
			    && Input.GetKeyDown(KeyCode.LeftArrow)) {
				ShowPreviousScene();
			}
			if ((Input.GetKey(KeyCode.RightAlt) || Input.GetKey(KeyCode.LeftAlt))
			    && Input.GetKeyDown(KeyCode.RightArrow)) {
				ShowNextScene();
			}
			if ((Input.GetKey(KeyCode.RightAlt) || Input.GetKey(KeyCode.LeftAlt))
			    && Input.GetKeyDown(KeyCode.Q)) {
				Application.Quit();
			}
			if ((Input.GetKey(KeyCode.RightAlt) || Input.GetKey(KeyCode.LeftAlt))
				&& Input.GetKeyDown(KeyCode.D)) {
				ToggleDebugDisplay();
			}
		}

		public void ShowNextScene() {

			int newLevelIndex = currentLevelIndex;
			newLevelIndex++;
			if (newLevelIndex >= UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings) {
				newLevelIndex = 1;  // Don't load Start scene
			}

			// Cleanup and load the new scene.
			StartCoroutine(SceneCleanupThenLoadNew(newLevelIndex));

		}

		public void ShowPreviousScene() {

			int newLevelIndex = currentLevelIndex;
			newLevelIndex--;
			if (newLevelIndex < 1) {
				newLevelIndex = UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings-1;
			}

			// Cleanup and load the new scene.
			StartCoroutine(SceneCleanupThenLoadNew(newLevelIndex));
		}

		public void ToggleAutoSceneSwitching() {

			if (!doAutoSceneSwitching) {
				// Start auto scene switching
				doAutoSceneSwitching = true;
				uiAutoSwitchButtonText.text = "Pause Auto Scene Switching\nAlt-P";
				Debug.Log("SceneManager - Update: .....automatic scene switching started.....");
			} else {
				// Stop the scene switcher.
				doAutoSceneSwitching = false;
				uiAutoSwitchButtonText.text = "Resume Auto Scene Switching\nAlt-P";
				Debug.Log("SceneManager - Update: .....automatic scene switching stopped.....");
			}
		}

		public void ToggleDebugDisplay() {
			
			showSceneDebug = !showSceneDebug;
			sceneTextTarget.enabled = showSceneDebug;
			debugString.Length = 0;
			debugString.AppendLine(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
			sceneTextTarget.text = debugString.ToString();
			sceneFPSMeter.SetFramerateDisplay(showSceneDebug);

			if (showSceneDebug) {
				uiDebugButtonText.text = "Hide Debug\nAlt-D";
			} else {
				uiDebugButtonText.text = "Show Debug\nAlt-D";
			}
		}
	}
}
