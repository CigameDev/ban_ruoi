// Participle Copyright (c) 2017 James Allen and Cogent Whir
//

/* ---------------------------------------------------------------------
   Change History:

   - 30 Aug 2017 - Created.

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

	/* -----------------------------------------------------------------------------------------------------
		-- DashboardManager --
		
		This script controls the top-level functions for viewing particle event
		dispatchers.

		To-Do:
        - Add debug interface to show num particles being tracked and dispatched.
        - Dashboard needs to handle case with multiple event dispatchers active.  Needs its own
          manager class?  Implement public interface for ParticleEventDispatcher.

	   ------------------------------------------------------------------------------------------------------ */
	/// <summary>
	/// This class provides the selection of the target dispatcher for the dashboard.
	/// </summary>
	/// <remarks>
	/// This script should appear on the game object that is the root of the dashboard UI.
	/// Typically this placed in the scene by dragging the Dashboard prefab into the 
	/// scene hierarchy.
	/// 
	/// The Dashboard prefab is found in Assets/Participle/Dashboard/Prefabs 
	/// </remarks>
	/// 
	public class DashboardManager : MonoBehaviour { 

		// Dispatcher selection components...
		private DashboardDropdown db_dispatcherDropdown;
		private Transform db_dispatcherContent;

		// List for constructing dispatcher dropdown list.
		private List<string> dispatchersList = new List<string>();

		// All dispatchers in the scene.
		private ParticleEventDispatcher[] dispatchersInScene;

		// Currently selected dispatcher.
		private ParticleEventDispatcher db_dispatcher = null;

		private void Awake() {

			db_dispatcherDropdown = this.transform.FindDeepChild("Dropdown - Dispatcher").GetComponent<DashboardDropdown>();
			db_dispatcherContent = this.transform.FindDeepChild("Panel - Dashboard Data").GetComponent<Transform>();
		}

		private void Start() {

			// Event handler for whenever the dropdown button is clicked. Used to populate the 
			// list with the currently available dispatchers just before displaying the list.
			db_dispatcherDropdown.dropdownOpenEvent.AddListener(RefreshDashboardDispatchersDropdown);

			// Event handler for whenever the dorpdown list selection is changed.
			db_dispatcherDropdown.onValueChanged.AddListener(this.DashboardDispatcherChange);

			// Initial dropdown selection is none.
			RefreshDashboardDispatchersDropdown(null);
			DashboardDispatcherChange(0);
		}

		// Set the list of dispatchers in the dropdown list.
		private void RefreshDashboardDispatchersDropdown(PointerEventData eventData) {

			// Clear current dropdown contents.
			db_dispatcherDropdown.ClearOptions();

			// First entry in options list is always "none".
			dispatchersList.Clear();
			dispatchersList.Add("none");
			db_dispatcherDropdown.AddOptions(dispatchersList);

			// If current db_ParticleID is not valid, we're done.
			//if (!particleInfo.ContainsKey(db_ParticleID)) {
				//db_triggerMonDropdown.RefreshShownValue();
			//	return;
			//}

			// Get all the dispatchers in the scene.
			dispatchersInScene = FindObjectsOfType<ParticleEventDispatcher>();

			// Loop thru the dispatchers in the scene and construct dispatchers list.
			dispatchersList.Clear();
			StringBuilder dispatcherName = new StringBuilder(256);
			ParticleEventDispatcher dispatcher;
			for (int i = 0; i < dispatchersInScene.Length; i++) {
				dispatcherName.Length = 0;
				dispatcher = dispatchersInScene[i];
				dispatcherName.Append(i.ToString("D3"));
				dispatcherName.Append(" ");

				dispatcherName.Append(dispatcher.gameObject.name);

				dispatchersList.Add(dispatcherName.ToString());
			}

			// Set dropdown options list.
			db_dispatcherDropdown.AddOptions(dispatchersList);
			//db_triggerMonDropdown.RefreshShownValue();
		}

		// Invoked when user selects a new dispatcher for viewing.
		private void DashboardDispatcherChange(int index) {

			//print("DashboardTriggerChange called...");

			//db_triggerMonIndex = index;

			// The dispatcher dropdown list always has "none" as the first entry,
			// so need to subtract 1 to get dispatchersInScene index.
			if (index > 0) {
				if (db_dispatcher != null) {
					// Stop showing previously selected dispatcher's data.
					db_dispatcher.DetachDashboard();
				} else {
					// Reveal dispatcher data.
					SetEnableState(db_dispatcherContent.gameObject, true);
				}

				// Show newly selected dispatcher's data.
				db_dispatcher = dispatchersInScene[index - 1];
				db_dispatcher.AttachDashboard();

			} else {
				// "none" selected.  Hide the data display.
				SetEnableState(db_dispatcherContent.gameObject, false);
				if (db_dispatcher != null) {
					// Stop showing previously selected dispatcher's data.
					db_dispatcher.DetachDashboard();
				}
				db_dispatcher = null;
			}
		}

		private void SetEnableState(GameObject go, bool setting) {

			if (go.activeSelf != setting) {
				go.SetActive(setting);
				LayoutRebuilder.MarkLayoutForRebuild(go.transform as RectTransform);
			}
		}
	}
		
		
}
