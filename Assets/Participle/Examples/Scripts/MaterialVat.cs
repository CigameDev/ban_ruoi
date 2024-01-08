using UnityEngine;
using System.Collections;

namespace CogentWhir.Participle.Examples {

	public class MaterialVat : MonoBehaviour {

		public Material[] vatMaterials;
		public bool setColorsAtStart = false;

		public void Awake() {

			//print("MaterialVat - Start: called for " + this.name);

			// Assign a random color to each material.
			if (setColorsAtStart) {
				foreach (Material mat in vatMaterials) {
					mat.SetColor("_TintColor", Random.ColorHSV(0, 1, 0, 1, 0, 1, 1, 1));
					//print("matColor=" + mat.color);
					// If the material has a second color property, set it too.
					if (mat.HasProperty("_SecondColor")) {
						Color secondColor = Random.ColorHSV(0, 1, 0, 1, 0, 1, 1, 1);
						mat.SetColor("_SecondColor", secondColor);
					}
				}
			}
		}

		public Material GetRandom() {
			int i = Random.Range(0, vatMaterials.Length);
			return vatMaterials[i];
		}
	}

}
