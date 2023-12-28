// Participle Copyright (c) 2017 James Allen and Cogent Whir
//

using UnityEngine;  
using UnityEditor;  
using UnityEditorInternal;
using System.Text;
using CogentWhir.Participle;

[CustomEditor(typeof(ParticleEventDispatcher))]
public class ParticleEventDispatcherEditor : Editor {  

	private ReorderableList list;

	private float verticalElementSpacing = 4;

	private SerializedProperty triggerType;
	private SerializedProperty triggerMode;

	// Use string builder to avoid GC issues. 
	private StringBuilder particlePropertyLabel = new StringBuilder(256);
	private StringBuilder particlePropertyTip = new StringBuilder(256);
	private string tipFormatStr;
	private string tipType;
	private string tipMode;

	// The trigger mode available is dependent on the trigger type selected.
	// Due to this, we must create a custom popup menu per type, rather than using the default
	// PropertyField for the trigger mode enum.
	private string[] timeLivedModes = {"One Shot", "Repeat By Increment"};
	private string[] distanceTraveledModes = {"One Shot", "Repeat By Increment"};
	private string[] sizeModes = {"One Shot", "Repeat", "Repeat By Increment", "Repeat By Decrement"};
	private string[] remainingLifetimeModes = {"One Shot", "Repeat By Decrement"};
	private string[] distanceToModes = {"One Shot", "Repeat", "Repeat By Increment", "Repeat By Decrement"};
	private string[] frameModes = {"None"};
	private string[] customTriggerModes = {"None"};
	private string[] speedModes = { "One Shot", "Repeat", "Repeat By Increment", "Repeat By Decrement" };

	// Custom mode popup current index and set of names.
	private int modePopupIndex = 0;
	private string[] modePopupNames;

	// The URL for viewing the on-line documentation.
	private string webDocs = "https://cogentwhir.com/uploads/participle/documentation_v1_2/html/index.html";

	private void OnEnable() {

		// Create the reorderable list that will be used to contain the UI elements.
		list = new ReorderableList(serializedObject, 
			serializedObject.FindProperty("globalTriggers"), 
			true, true, true, true);

		// Use this method to draw the header.
		list.drawHeaderCallback = DrawHeader;

		// Use this method to draw each element.
		list.drawElementCallback = DrawElement;

		list.elementHeightCallback = CalculateElementHeight;

	}

	public override void OnInspectorGUI() {

		DrawHelp();

		DrawDefaultInspector();

		serializedObject.Update();
		list.DoLayoutList();
		serializedObject.ApplyModifiedProperties();

	}

	public void DrawHelp() {

		GUILayout.Space(5);
		if(GUILayout.Button("View Participle Documentation"))
		{
			Application.OpenURL(webDocs);
		}
		GUILayout.Space(5);
	}

	public void DrawHeader(Rect rect) {

		EditorGUI.LabelField(rect, "Conditional Event Triggers");
	}

	public void DrawElement(Rect rect, int index, bool isActive, bool isFocused) {
		
		var element = list.serializedProperty.GetArrayElementAtIndex(index);

		float r1ElementWidth = rect.width/2;

		// First row contains trigger name.
		rect.y += verticalElementSpacing;
		particlePropertyTip.Length = 0;
		particlePropertyTip.Append("Optional name for this event trigger.");
		EditorGUI.PropertyField(
			new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
			element.FindPropertyRelative("name"), new GUIContent("Name", particlePropertyTip.ToString()));

		// Next row contains type and mode.
		triggerType = element.FindPropertyRelative("type");
		rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
		EditorGUI.PropertyField(
			new Rect(rect.x, rect.y, r1ElementWidth, EditorGUIUtility.singleLineHeight),
			triggerType, GUIContent.none);

		// Set the mode popup to reflect the serialized property value. 
		triggerMode = element.FindPropertyRelative("mode");
		modePopupIndex = GetModePopupFromProperty();

		modePopupIndex = EditorGUI.Popup(new Rect(rect.x + r1ElementWidth, rect.y, r1ElementWidth, EditorGUIUtility.singleLineHeight), 
			modePopupIndex, modePopupNames);

		triggerMode.enumValueIndex = GetModePropertyValueFromPopup();

		// The labels/tips that we will use for the particle property value will depend on the trigger mode.
		// For RepeatBy mode events we want to display "Start <property_name>".
		particlePropertyLabel.Length = 0;
		particlePropertyTip.Length = 0;
		tipFormatStr = "The {0} that will trigger the event{1}.";
		tipMode = "";
		if (triggerMode.enumValueIndex == (int)EventTriggerMode.RepeatByIncrement 
			|| triggerMode.enumValueIndex == (int)EventTriggerMode.RepeatByDecrement) {
			particlePropertyLabel.Append("Start ");
			tipMode = " the first time";
		} 

		// Particle property target value.
		// Next row content is dependent on the type selected.
		if (triggerType.enumValueIndex == (int)EventTriggerType.TimeLived) {
			particlePropertyLabel.Append("Time");
			tipType = "time lived";
			particlePropertyTip.AppendFormat(tipFormatStr, tipType, tipMode);
			rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
			EditorGUI.PropertyField(
				new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
				element.FindPropertyRelative("timeLived"), new GUIContent(particlePropertyLabel.ToString(), particlePropertyTip.ToString()));
		} else if (triggerType.enumValueIndex == (int)EventTriggerType.DistanceTraveled) {
			particlePropertyLabel.Append("Distance");
			particlePropertyTip.AppendFormat(tipFormatStr, "distance travelled", tipMode);
			rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
			EditorGUI.PropertyField(
				new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
				element.FindPropertyRelative("distanceTraveled"), new GUIContent(particlePropertyLabel.ToString(), particlePropertyTip.ToString()));
		} else if (triggerType.enumValueIndex == (int)EventTriggerType.Size) {
			particlePropertyLabel.Append("Size");
			particlePropertyTip.AppendFormat(tipFormatStr, "particle size", tipMode);
			rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
			EditorGUI.PropertyField(
				new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
				element.FindPropertyRelative("size"), new GUIContent(particlePropertyLabel.ToString(), particlePropertyTip.ToString()));
		} else if (triggerType.enumValueIndex == (int)EventTriggerType.RemainingLifetime) {
			particlePropertyLabel.Append("Time");
			particlePropertyTip.AppendFormat(tipFormatStr, "remaining lifetime", tipMode);
			rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
			EditorGUI.PropertyField(
				new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
				element.FindPropertyRelative("remainingLifetime"), new GUIContent(particlePropertyLabel.ToString(), particlePropertyTip.ToString()));
		} else if (triggerType.enumValueIndex == (int)EventTriggerType.DistanceTo) {
			particlePropertyLabel.Append("Distance");
			particlePropertyTip.AppendFormat(tipFormatStr, "distance to the transform", tipMode);
			rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
			EditorGUI.PropertyField(
				new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
				element.FindPropertyRelative("distanceTo"), new GUIContent(particlePropertyLabel.ToString(), particlePropertyTip.ToString()));

			// For DistanceTo, the next row is a Transform reference.
			particlePropertyLabel.Length = 0;
			particlePropertyTip.Length = 0;
			particlePropertyLabel.Append("Target");
			particlePropertyTip.Append("The target transform.");
			rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
			EditorGUI.PropertyField(
				new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
				element.FindPropertyRelative("distanceToTarget"), 
				new GUIContent(particlePropertyLabel.ToString(), particlePropertyTip.ToString()));

		} else if (triggerType.enumValueIndex == (int)EventTriggerType.Frame) {
			// Frame type trigger has no target value field.
		} else if (triggerType.enumValueIndex == (int)EventTriggerType.Custom) {
			// Custom type trigger has an event handler list.
			rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
			EditorGUI.PropertyField(
				new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
				element.FindPropertyRelative("customEvaluator"), GUIContent.none);
		} else if (triggerType.enumValueIndex == (int)EventTriggerType.Speed) {
			particlePropertyLabel.Append("Speed");
			particlePropertyTip.AppendFormat(tipFormatStr, "particle speed", tipMode);
			rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
			EditorGUI.PropertyField(
				new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
				element.FindPropertyRelative("speed"), new GUIContent(particlePropertyLabel.ToString(), particlePropertyTip.ToString()));
		}

		// Next row content is dependent on the mode selected.
		if (triggerMode.enumValueIndex == (int)EventTriggerMode.Repeat ||
			triggerMode.enumValueIndex == (int)EventTriggerMode.RepeatByIncrement ||
			triggerMode.enumValueIndex == (int)EventTriggerMode.RepeatByDecrement) {

			particlePropertyTip.Length = 0;
			if (triggerMode.enumValueIndex == (int)EventTriggerMode.RepeatByIncrement) {
				// Show an increment field.
				rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
				particlePropertyTip.Append("The delta from the previous value that will cause the next event to trigger.");
				EditorGUI.PropertyField(
					new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
					element.FindPropertyRelative("increment"), new GUIContent("Increment", particlePropertyTip.ToString()));

			} else if (triggerMode.enumValueIndex == (int)EventTriggerMode.RepeatByDecrement) {
				// Show a decrement field.
				particlePropertyTip.Append("The delta from the previous value that will cause the next event to trigger.");
				rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
				EditorGUI.PropertyField(
					new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
					element.FindPropertyRelative("decrement"), new GUIContent("Decrement", particlePropertyTip.ToString()));
			}

			// Any repeatable mode will include a repeat count type option menu.				
			rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
			EditorGUI.PropertyField(
				new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
				element.FindPropertyRelative("repeatCountType"), GUIContent.none);

			// If repeat count type is RepeatByCount, show trigger limit field.
			if (element.FindPropertyRelative("repeatCountType").enumValueIndex 
					== (int)EventTriggerRepeatCount.RepeatForCount) {

				rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
				if (element.FindPropertyRelative("triggerLimit").intValue < 1) {
					element.FindPropertyRelative("triggerLimit").intValue = 1;
				}
				EditorGUI.PropertyField(
					new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
					element.FindPropertyRelative("triggerLimit"), new GUIContent("Count (>= 1)"));
				if (element.FindPropertyRelative("triggerLimit").intValue < 1) {
					element.FindPropertyRelative("triggerLimit").intValue = 1;
				}
			}

		} else {
			// For testing...
			/*
			rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
			EditorGUI.PropertyField(
				new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
				element.FindPropertyRelative("triggerLimit"), new GUIContent("Trigger Limit"));
			*/
		}

		// Match value tolerance. 
		if (triggerMode.enumValueIndex != (int)EventTriggerMode.None) { 
			rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
			if (element.FindPropertyRelative("toleranceFloat").floatValue == 0) {
				element.FindPropertyRelative("toleranceFloat").floatValue = 0.1f;
			}
			EditorGUI.PropertyField(
				new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
				element.FindPropertyRelative("toleranceFloat"), new GUIContent("Match Tolerance", 
				"+/- range for the target property value that will count as a match."));
		}

		// Final row is the reorderable list of event handlers.
		if (triggerType.enumValueIndex != (int)EventTriggerType.Custom) { 
			rect.y += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
		} else {
			rect.y += EditorGUI.GetPropertyHeight(element.FindPropertyRelative("customEvaluator")) 
				+ verticalElementSpacing;
		}
		EditorGUI.PropertyField(
			new Rect(rect.x, rect.y, rect.width, EditorGUIUtility.singleLineHeight),
			element.FindPropertyRelative("eventHandlers"), GUIContent.none);

	}

	private float CalculateElementHeight(int index) {

		float margin = EditorGUIUtility.standardVerticalSpacing;

		var element = list.serializedProperty.GetArrayElementAtIndex(index);
		triggerType = element.FindPropertyRelative("type");
		triggerMode = element.FindPropertyRelative("mode");

		// There is always a name field.
		float elementHeight = (EditorGUIUtility.singleLineHeight + verticalElementSpacing) + 10;

		// There is always a row for type and mode.
		elementHeight += EditorGUIUtility.singleLineHeight + verticalElementSpacing;

		// Standard event types...
		if (triggerType.enumValueIndex == (int)EventTriggerType.TimeLived ||
			triggerType.enumValueIndex == (int)EventTriggerType.DistanceTraveled ||
			triggerType.enumValueIndex == (int)EventTriggerType.Size ||
			triggerType.enumValueIndex == (int)EventTriggerType.RemainingLifetime ||
			triggerType.enumValueIndex == (int)EventTriggerType.DistanceTo ||
		    triggerType.enumValueIndex == (int)EventTriggerType.Speed) {

			// The particle property target value field.
			elementHeight += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
		
			// For a DistanceTo type, we also have a target transform field.
			if (triggerType.enumValueIndex == (int)EventTriggerType.DistanceTo) {
				elementHeight += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
			}

			// RepeatByIncrement/Decrement include a corresponding field.
			if (triggerMode.enumValueIndex == (int)EventTriggerMode.RepeatByIncrement 
				|| triggerMode.enumValueIndex == (int)EventTriggerMode.RepeatByDecrement) {
				elementHeight += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
			}

			// All repeatable type events have a repeat type option menu button.
			if (triggerMode.enumValueIndex != (int)EventTriggerMode.OneShot) {
				elementHeight += EditorGUIUtility.singleLineHeight + verticalElementSpacing;

				// If the option menu selection is RepeatForCount, there is count field.
				if (element.FindPropertyRelative("repeatCountType").enumValueIndex == (int)EventTriggerRepeatCount.RepeatForCount) {
					elementHeight += EditorGUIUtility.singleLineHeight + verticalElementSpacing;
				}
			}

			// The match value tolerance field.
			elementHeight += EditorGUIUtility.singleLineHeight + verticalElementSpacing;

		} else if (triggerType.enumValueIndex == (int)EventTriggerType.Custom) {
			// Event list widget for specifying the custom event handler delegate.
			elementHeight += EditorGUI.GetPropertyHeight(element.FindPropertyRelative("customEvaluator"));
		}

		// There is always a widget for event handlers.
		elementHeight += EditorGUI.GetPropertyHeight(element.FindPropertyRelative("eventHandlers"));

		return elementHeight + margin;
	}


	private int GetModePopupFromProperty( ) {

		switch (triggerType.enumValueIndex) {
		case (int)EventTriggerType.TimeLived:
			modePopupNames = timeLivedModes;
			break;
		case (int)EventTriggerType.DistanceTraveled:
			modePopupNames = distanceTraveledModes;
			break;
		case (int)EventTriggerType.Size:
			modePopupNames = sizeModes;
			break;
		case (int)EventTriggerType.RemainingLifetime:
			modePopupNames = remainingLifetimeModes;
			break;
		case (int)EventTriggerType.DistanceTo:
			modePopupNames = distanceToModes;
			break;
		case (int)EventTriggerType.Frame:
			modePopupNames = frameModes;
			break;
		case (int)EventTriggerType.Custom:
			modePopupNames = customTriggerModes;
			break;
			case (int)EventTriggerType.Speed:
			modePopupNames = speedModes;
			break;
		}

		string propertyModeName = triggerMode.enumDisplayNames[triggerMode.enumValueIndex];

		int popupIndex = ArrayUtility.IndexOf(modePopupNames, propertyModeName);
		if (popupIndex == -1) {
			// A more restrictive trigger type was selected and the previously selected trigger
			// mode is not valid. Reset to entry zero.
			popupIndex = 0;
		}

		return popupIndex;

	}

	private int GetModePropertyValueFromPopup() {

		string selectedModeName = modePopupNames[modePopupIndex];

		return ArrayUtility.IndexOf(triggerMode.enumDisplayNames, selectedModeName);
	}
		
}

