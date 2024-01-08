using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// @cond INTERNAL
public class UILayoutRebuild : MonoBehaviour {

	private void OnDisable() {

		LayoutRebuilder.MarkLayoutForRebuild (transform as RectTransform);
	}

	private void OnEnable() {

		LayoutRebuilder.MarkLayoutForRebuild (transform as RectTransform);
	}
}
/// @endcond