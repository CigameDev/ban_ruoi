// Participle Copyright (c) 2017 James Allen and Cogent Whir
//

/* ---------------------------------------------------------------------
   Change History:

   - 30 Jul 2017 - Created.

   --------------------------------------------------------------------- */

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;
using System.Collections; 
using System.Collections.Generic;
using System.Text;
using CogentWhir.Participle.Utilities;

namespace CogentWhir.Participle {

	// This part of the class provides the dashboard features for the particle event 
	// dispatcher.  It is separated into this file for the sake of clarity and to keep
	// the dashboard support in a single file.

	public partial class ParticleEventDispatcher : MonoBehaviour { 

		/// <summary>
		/// Whether or not the dashboard will be showing data for this dispatcher.
		/// </summary>
		[HideInInspector]
		public bool showDashboard = false;

		// ------------------------------------------------------------------
		// -- Dashboard UI Internals --
		// ------------------------------------------------------------------

		// Pause & Play buttons for particle system
		private Button db_pause;
		private Button db_play;
		private Text db_pauseText;
		private Text db_playText;
		private Animator db_pauseButtonAnim;
		private Animator db_playButtonAnim;

		// Dispatcher info components...
		private Text db_numLivingText;
		private Text db_numDeceasedText;
		private Text db_numDispatchDisabledText;

		// Particle Info components...
		private DashboardDropdown db_particleIdDropdown;
		private Toggle db_dispatchToggle;
		private Text db_timeLivedText;
		private Text db_distanceTraveledText;

		// Index in the particle id dropdown menu for the particle being displayed.
		//private int db_ParticleIdDropdownIndex;

		// Particle ID for particle being displayed
		private uint db_ParticleID;

		// Trigger monitor components...
		private DashboardDropdown db_triggerMonDropdown;

		// Trigger dropdown index for event trigger being displayed.
		//private int db_triggerMonIndex;

		// The trigger state currently being displayed in the trigger monitor.
		private ParticleEventDispatcher.EventTriggerState db_triggerState;

		// Trigger monitor components...
		private Transform db_contentPane;

		private Text db_triggerTypeText;
		private Text db_triggerModeText;

		private Text db_triggerTargetLabel;
		private Text db_triggerTargetValue;
		private Text db_triggerTargetTransformLabel;
		private Text db_triggerTargetTransformValue;
		private Text db_triggerDeltaLabel;
		private Text db_triggerDeltaValue;
		private Text db_triggerLimitValue;
		private Text db_triggerToleranceValue;

		private Text db_numTimesTriggeredValue; 
		private Text db_nextTriggerLabel;
		private Text db_nextTriggerValue;
		private Text db_numEventHandlersValue;
		private Text db_avgTicksInHandlersValue;

		private bool db_Initialized = false;
		private bool db_Paused = false;

		// List for constructing particleID options dropdown list.
		private List<string> particleIdOptionsList = new List<string>();

		// List for constructing trigger monitor options dropdown list.
		private List<string> triggerOptionsList = new List<string>();

		// Sort object for ordering particle id strings in numeric order.
		private NumericStringComparer nsc = new NumericStringComparer();

		// For computing average number of ticks.
		private double avgTicksInHandler;
			
		// This is called the first time a particle event dispatcher is
		// attached to the dashboard.  It performs initializations that only need to 
		// happen once per dispatcher instance.
		private void InitDashboard() {

			// Does the dashboard UI prefab exist in the scene?
			Transform dashboard = GameObject.Find("Participle Dashboard").transform;
			if (dashboard == null) {

				// To-do: Instantiate the dashboard.
				print("dashboard not found!");
			}

			db_Initialized = true;

			db_pause = dashboard.FindDeepChild("Button - Pause").GetComponent<Button>();
			db_pauseText = db_pause.transform.FindDeepChild("Text - Pause").GetComponent<Text>();
			db_pauseButtonAnim = db_pause.gameObject.GetComponent<Animator>();
			db_play = dashboard.FindDeepChild("Button - Play").GetComponent<Button>();
			db_playText = db_play.transform.FindDeepChild("Text - Play").GetComponent<Text>();
			db_playButtonAnim = db_play.gameObject.GetComponent<Animator>();

			db_numLivingText = dashboard.FindDeepChild("Text - Num Living Value").GetComponent<Text>();
			db_numDeceasedText = dashboard.FindDeepChild("Text - Num Deceased Value").GetComponent<Text>();
			db_numDispatchDisabledText = dashboard.FindDeepChild("Text - Num Dispatch Disabled Value").GetComponent<Text>();

			db_dispatchToggle = dashboard.FindDeepChild("Toggle - Dispatch Events").GetComponent<Toggle>();
			db_timeLivedText = dashboard.FindDeepChild("Text - Time Lived Value").GetComponent<Text>();
			db_distanceTraveledText = dashboard.FindDeepChild("Text - Distance Traveled Value").GetComponent<Text>();

			db_particleIdDropdown = dashboard.FindDeepChild("Dropdown - Particle ID").GetComponent<DashboardDropdown>();

			db_triggerMonDropdown = dashboard.FindDeepChild("Dropdown - Trigger Monitor").GetComponent<DashboardDropdown>();

			db_contentPane = dashboard.FindDeepChild("Content - Trigger Monitor");
			db_triggerTypeText = dashboard.FindDeepChild("Text - Trigger Type Value").GetComponent<Text>();
			db_triggerModeText = dashboard.FindDeepChild("Text - Trigger Mode Value").GetComponent<Text>();
			db_triggerTargetLabel = dashboard.FindDeepChild("Text - Target Label").GetComponent<Text>();
			db_triggerTargetValue = dashboard.FindDeepChild("Text - Target Value").GetComponent<Text>();
			db_triggerTargetTransformLabel = dashboard.FindDeepChild("Text - Target Transform Label").GetComponent<Text>();
			db_triggerTargetTransformValue = dashboard.FindDeepChild("Text - Target Transform Value").GetComponent<Text>();
			db_triggerDeltaLabel = dashboard.FindDeepChild("Text - Delta Label").GetComponent<Text>();
			db_triggerDeltaValue = dashboard.FindDeepChild("Text - Delta Value").GetComponent<Text>();
			db_triggerLimitValue = dashboard.FindDeepChild("Text - Trigger Limit Value").GetComponent<Text>();
			db_triggerToleranceValue = dashboard.FindDeepChild("Text - Tolerance Value").GetComponent<Text>();
			db_numTimesTriggeredValue = dashboard.FindDeepChild("Text - Num Times Triggered Value").GetComponent<Text>();
			db_nextTriggerLabel = dashboard.FindDeepChild("Text - Next Trigger Label").GetComponent<Text>();
			db_nextTriggerValue = dashboard.FindDeepChild("Text - Next Trigger Value").GetComponent<Text>();
			db_numEventHandlersValue = dashboard.FindDeepChild("Text - Num Event Handlers Value").GetComponent<Text>();
			db_avgTicksInHandlersValue = dashboard.FindDeepChild("Text - Ticks In Handlers Value").GetComponent<Text>();

			db_ParticleID = 0;
			db_particleIdDropdown.value = 0;

		}

		// We don't want the following methods to appear in the user docs.
		/// @cond INTERNAL

		// This is called each time a particle event dispatcher is selected to display its
		// information in the dashboard UI.
		public void AttachDashboard() {

			if (!db_Initialized) {
				InitDashboard();
			}

			// Our listeners must be added each we're attached to the dashboard.
			db_pause.onClick.AddListener(DashboardPause);
			db_play.onClick.AddListener(DashboardPlay);
			db_particleIdDropdown.dropdownOpenEvent.AddListener(RefreshDashboardParticleIdDropdown);
			db_particleIdDropdown.onValueChanged.AddListener(this.DashboardParticleIDChange);
			db_triggerMonDropdown.onValueChanged.AddListener(this.DashboardTriggerChange);
			db_triggerMonDropdown.dropdownOpenEvent.AddListener(RefreshDashboardTriggerDropdown);

			RefreshDashboardParticleIdDropdown(null);
			RefreshDashboardTriggerDropdown(null);

			// To-Do: Consider is it possible to preserve particle ID and trigger mon selections
			// across detach for all situations?  particleID is unique but trigger mon may not be?
			// How about preface triggerMon list entry with its uid?
			// If this approach is to be taken, will need to record current selections by name (e.g. at
			// detach time) and have functions to find list index from the name at attach time. 
			db_particleIdDropdown.value = 0;
			db_triggerMonDropdown.value = 0;

			if (db_Paused) {
				DashboardPause();
			} else {
				DashboardPlay();
			}

			showDashboard = true;
		}

		// This is called each time a particle event dispatcher should no longer display its
		// information in the dashboard UI.
		public void DetachDashboard() {

			// Our listeners must be removed each we're detached from the dashboard.
			db_pause.onClick.RemoveListener(DashboardPause);
			db_play.onClick.RemoveListener(DashboardPlay);
			db_particleIdDropdown.dropdownOpenEvent.RemoveListener(RefreshDashboardParticleIdDropdown);
			db_particleIdDropdown.onValueChanged.RemoveListener(this.DashboardParticleIDChange);
			db_triggerMonDropdown.onValueChanged.RemoveListener(this.DashboardTriggerChange);
			db_triggerMonDropdown.dropdownOpenEvent.RemoveListener(RefreshDashboardTriggerDropdown);

			showDashboard = false;

		}
			
		// Set the list of trigger monitor dropdown options for the current dashboard particle.
		private void RefreshDashboardTriggerDropdown(PointerEventData eventData) {

			// Clear current dropdown contents.
			db_triggerMonDropdown.ClearOptions();

			// First entry in options list is always "none".
			triggerOptionsList.Clear();
			triggerOptionsList.Add("none");
			db_triggerMonDropdown.AddOptions(triggerOptionsList);

			// If current db_ParticleID is not valid, we're done.
			if (!particleInfo.ContainsKey(db_ParticleID)) {
				//db_triggerMonDropdown.RefreshShownValue();
				return;
			}

			// Loop thru triggers for this particle and construct trigger options list.
			triggerOptionsList.Clear();
			StringBuilder triggerName = new StringBuilder(256);
			EventTriggerState triggerState;
			for (int i = 0; i < particleInfo[db_ParticleID].triggerStates.Count; i++) {
				triggerName.Length = 0;
				triggerState = particleInfo[db_ParticleID].triggerStates[i];
				triggerName.Append(i.ToString("D3"));
				triggerName.Append(" ");
				if (triggerState.triggerDescriptor.name != null && triggerState.triggerDescriptor.name != "") {
					triggerName.Append(triggerState.triggerDescriptor.name);
				} else {
					triggerName.Append("No Name");
				}
				triggerOptionsList.Add(triggerName.ToString());
			}

			// Set dropdown options list.
			db_triggerMonDropdown.AddOptions(triggerOptionsList);
			//db_triggerMonDropdown.RefreshShownValue();
		}

		// Set the list of particle ID options for the current particle event dispatcher.
		public void RefreshDashboardParticleIdDropdown(PointerEventData eventData) {

			// Clear current dropdown contents.
			db_particleIdDropdown.ClearOptions();

			// First entry in options list is always "none".
			particleIdOptionsList.Clear();
			particleIdOptionsList.Add("none");
			db_particleIdDropdown.AddOptions(particleIdOptionsList);

			// If nothing to show, we're done.
			if (numParticlesLiving <= 0) {
				//db_particleIdDropdown.RefreshShownValue();
				return;
			}
				
			// Loop thru particleInfo dictionary keys and construct a particle ID options list.
			particleIdOptionsList.Clear();
			string idString;
			foreach (uint key in particleInfo.Keys) {
				idString = key.ToString();
				particleIdOptionsList.Add(idString);
			}
				
			// Set dropdown options list.
			particleIdOptionsList.Sort(0, particleIdOptionsList.Count, nsc);
			db_particleIdDropdown.AddOptions(particleIdOptionsList);
			db_particleIdDropdown.RefreshShownValue();
	
		}

		// Called every frame to update dashboard contents.
		private void UpdateDashboard() {

			db_numLivingText.text = numParticlesLiving.ToString();
			db_numDeceasedText.text = numParticlesDeceased.ToString();
			db_numDispatchDisabledText.text = numParticlesDispatchDisabled.ToString();

			if (numParticlesLiving > 0 && particleInfo.ContainsKey(db_ParticleID)) {
				db_dispatchToggle.isOn = particleInfo[db_ParticleID].dispatchEvents;
				db_timeLivedText.text = particleInfo[db_ParticleID].timeLived.ToString("F2");
				db_distanceTraveledText.text = particleInfo[db_ParticleID].distanceTraveled.ToString("F2");
			} else {
				// No info available to show for particle panel.
				// Reset everything to zero for particle info.
				db_ParticleID = 0;
				db_particleIdDropdown.value = 0;
				db_triggerMonDropdown.value = 0;
				DashboardTriggerChange(0);
				db_dispatchToggle.isOn = false;
				db_timeLivedText.text = "0";
				db_distanceTraveledText.text = "0";
			}

			UpdateTriggerInfo();
		}

		// Called every frame to update trigger monitor contents.
		private void UpdateTriggerInfo() {

			if (db_triggerState != null) {
				db_triggerTypeText.text = db_triggerState.triggerDescriptor.type.ToString();
				db_triggerModeText.text = db_triggerState.triggerDescriptor.mode.ToString();

				// Update dynamic UI type-based fields.
				db_nextTriggerValue.text = db_triggerState.nextTriggerFloat.ToString();	
				db_numTimesTriggeredValue.text = db_triggerState.numTimesTriggered.ToString();

				// To-do: What about event handlers added by script?
				// This is currently giving incorrect result for any non-persistent listeners.
				db_numEventHandlersValue.text = db_triggerState.triggerDescriptor.eventHandlers.GetPersistentEventCount().ToString();


				avgTicksInHandler = 0.0f;
				if (db_triggerState.numTimesTriggered > 0) {
					avgTicksInHandler = db_triggerState.ticksInEventHandlers / db_triggerState.numTimesTriggered;
				}
				db_avgTicksInHandlersValue.text = avgTicksInHandler.ToString("F1");
			} 
		}

		private void SetEnableState(GameObject go, bool setting) {

				// Set enable state for this game object.
				go.SetActive(setting);

				// Recursively set enable state for all children.
				foreach (Transform t in go.transform) {
					SetEnableState(t.gameObject, setting);
				}
				//LayoutRebuilder.MarkLayoutForRebuild(transform as RectTransform);
		}

		// Invoked when user clicks pause button.
		public void DashboardPause() {

			//print("DashboardPause called...");

			doDispatch = false;
			partSystem.Pause();

			db_pauseText.text = "Paused";
			db_pauseButtonAnim.Play("Alert - Red");

			db_playText.text = "Play";
			db_playButtonAnim.Play("Normal");

			db_Paused = true;
		}

		// Invoked when user clicks play button.
		public void DashboardPlay() {

			doDispatch = true;
			partSystem.Play();

			db_pauseText.text = "Pause";
			db_pauseButtonAnim.Play("Normal");

			db_playText.text = "Playing";
			db_playButtonAnim.Play("Alert - Green");

			db_Paused = false;
		}

		// Invoked when user selects a new particle ID for viewing.
		public void DashboardParticleIDChange(int index) {

			//db_ParticleIdDropdownIndex = index;

			uint newID = 0;
			string particleIdString = db_particleIdDropdown.options[index].text;
			if (particleIdString == "none") {
				db_ParticleID = 0;
			} else if (UInt32.TryParse(particleIdString, out newID) && particleInfo.ContainsKey(newID)) {
				db_ParticleID = newID;
				//print("particleIdDropdown value=" + db_particleIdDropdown.value);
			} else {
				//Debug.LogWarning("PROGRAM ERROR: Participle dashboard encountered an invalid particle ID in the particle ID dropdown list.");
			}

			// A new particle selected means new trigger info.
			// To-do: Consider changing this to be more intelligent about maintaining the 
			// same trigger selection as the current particle.
			db_triggerMonDropdown.value = 0;
			DashboardTriggerChange(0);
		}

		// Invoked when user selects a new trigger condition for viewing.
		private void DashboardTriggerChange(int index) {

			//print("DashboardTriggerChange called...");

			//db_triggerMonIndex = index;

			// The trigger monitor dropdown list always has "none" as the first entry,
			// so need to subtract 1 to get trigger states index.
			if (index > 0) {
				db_triggerState = particleInfo[db_ParticleID].triggerStates[index - 1];

				// Enable entire content pane.
				SetEnableState(db_contentPane.gameObject, true);

				// Disable optional type-based fields until we determine if they're needed.
				SetEnableState(db_triggerTargetTransformLabel.transform.parent.gameObject, false);

				// Set the static UI values for the newly selected trigger.
				switch (db_triggerState.triggerDescriptor.type) {
				case EventTriggerType.TimeLived:
					db_triggerTargetLabel.text = "Time";
					db_triggerTargetValue.text = db_triggerState.triggerDescriptor.timeLived.ToString();
					db_nextTriggerLabel.text = "Next Time";
					db_triggerLimitValue.text = db_triggerState.triggerDescriptor.triggerLimit.ToString();
					break;
				case EventTriggerType.DistanceTraveled:
					db_triggerTargetLabel.text = "Distance";
					db_triggerTargetValue.text = db_triggerState.triggerDescriptor.distanceTraveled.ToString();
					db_nextTriggerLabel.text = "Next Distance";
					db_triggerLimitValue.text = db_triggerState.triggerDescriptor.triggerLimit.ToString();
					break;
				case EventTriggerType.Size:
					db_triggerTargetLabel.text = "Size";
					db_triggerTargetValue.text = db_triggerState.triggerDescriptor.size.ToString();
					db_nextTriggerLabel.text = "Next Size";
					db_triggerLimitValue.text = db_triggerState.triggerDescriptor.triggerLimit.ToString();
					break;
				case EventTriggerType.RemainingLifetime:
					db_triggerTargetLabel.text = "Time";
					db_triggerTargetValue.text = db_triggerState.triggerDescriptor.remainingLifetime.ToString();
					db_nextTriggerLabel.text = "Next Time";
					db_triggerLimitValue.text = db_triggerState.triggerDescriptor.triggerLimit.ToString();
					break;
				case EventTriggerType.DistanceTo:
					db_triggerTargetLabel.text = "Distance";
					db_triggerTargetValue.text = db_triggerState.triggerDescriptor.distanceTo.ToString();
					db_nextTriggerLabel.text = "Next Distance";
					SetEnableState(db_triggerTargetTransformLabel.transform.parent.gameObject, true);
					db_triggerTargetTransformValue.text = db_triggerState.triggerDescriptor.distanceToTarget.name;
					db_triggerLimitValue.text = db_triggerState.triggerDescriptor.triggerLimit.ToString();
					break;
				case EventTriggerType.Frame:
					SetEnableState(db_triggerTargetValue.transform.parent.gameObject, false);
					SetEnableState(db_nextTriggerLabel.transform.parent.gameObject, false);
					SetEnableState(db_triggerLimitValue.transform.parent.gameObject, false);
					SetEnableState(db_triggerToleranceValue.transform.parent.gameObject, false);
					break;
				case EventTriggerType.Custom:
					SetEnableState(db_triggerTargetValue.transform.parent.gameObject, false);
					SetEnableState(db_nextTriggerLabel.transform.parent.gameObject, false);
					SetEnableState(db_triggerLimitValue.transform.parent.gameObject, false);
					SetEnableState(db_triggerToleranceValue.transform.parent.gameObject, false);
					break;
				default:
					db_nextTriggerLabel.text = "Next ?";
					db_nextTriggerValue.text = "----";
					break;
				}


				// Disable optional mode-based fields until we determine if they're needed.
				SetEnableState(db_nextTriggerLabel.transform.parent.gameObject, false);
				SetEnableState(db_triggerDeltaLabel.transform.parent.gameObject, false);

				// RepeatBy mode events...
				if (db_triggerState.triggerDescriptor.mode == EventTriggerMode.RepeatByIncrement) {
					SetEnableState(db_nextTriggerLabel.transform.parent.gameObject, true);
					SetEnableState(db_triggerDeltaLabel.transform.parent.gameObject, true);
					db_triggerDeltaLabel.text = "Increment";
					db_triggerDeltaValue.text = db_triggerState.triggerDescriptor.increment.ToString();
				} else if (db_triggerState.triggerDescriptor.mode == EventTriggerMode.RepeatByDecrement) {
					SetEnableState(db_nextTriggerLabel.transform.parent.gameObject, true);
					SetEnableState(db_triggerDeltaLabel.transform.parent.gameObject, true);
					db_triggerDeltaLabel.text = "Decrement";
					db_triggerDeltaValue.text = db_triggerState.triggerDescriptor.decrement.ToString();
				}

				db_triggerToleranceValue.text = db_triggerState.triggerDescriptor.toleranceFloat.ToString();

			} else {
				// User selected "none".
				db_triggerState = null;

				// Disable content pane.
				SetEnableState(db_contentPane.gameObject, false);
			}
		}

		/// @endcond
	}
}
