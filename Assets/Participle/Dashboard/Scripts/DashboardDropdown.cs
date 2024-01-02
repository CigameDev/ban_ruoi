using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CogentWhir.Participle {

	/* -----------------------------------------------------------------------------------------------------
		-- DashboardDropdown --
		
		Implements a specialized version of Unity's Dropdown widget to be used with the Participle
		dashboard.

		By overriding OnPointerClick, we are able to update the dropdown list contents with a
		set of valid list options when the dropdown menu is displayed.

	   ------------------------------------------------------------------------------------------------------ */
	
	public class DashboardDropdown : Dropdown {

		// Event for registering interest in dropdown open clicks.
		public class OnDropdownOpen : UnityEvent<PointerEventData> {}
		public OnDropdownOpen dropdownOpenEvent = new OnDropdownOpen();

		public override void OnPointerClick(PointerEventData eventData) {

			//print("dropdown clicked");

			if (dropdownOpenEvent != null) {
				dropdownOpenEvent.Invoke(eventData);
			}

			base.OnPointerClick(eventData);
		}

	}
}
