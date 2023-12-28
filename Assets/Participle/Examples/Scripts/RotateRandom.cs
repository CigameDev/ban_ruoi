using UnityEngine;
using System.Collections;

namespace CogentWhir.Participle.Examples {
	
	public class RotateRandom : MonoBehaviour {

		public bool randomSign = false;

		public bool randomXOnStart = false;
		public float xMin = 5.0f;
		public float xMax = 10.0f;
		public bool randomYOnStart = false;
		public float yMin = 5.0f;
		public float yMax = 10.0f;
		public bool randomZOnStart = false;
		public float zMin = 5.0f;
		public float zMax = 10.0f;

		public Vector3 RotationSpeed;
		public Space spaceSetting = Space.Self;

		// Use this for initialization
		void Start () {

			if (randomXOnStart) {
				RotationSpeed.x = Random.Range(xMin, xMax);
			}
			if (randomYOnStart) {
				RotationSpeed.y = Random.Range(yMin, yMax);
			}
			if (randomZOnStart) {
				RotationSpeed.z = Random.Range(zMin, zMax);
			}

			if (randomSign) {
				RotationSpeed.x *= RandomSign();
				RotationSpeed.y *= RandomSign();
				RotationSpeed.z *= RandomSign();
			}
		}
		
		private int RandomSign() {
			int randomDirection = Random.Range(0, 2);
			if (randomDirection == 0) {
				return 1;
			} else {
				return -1;
			}
		}
			
		void LateUpdate () {

			this.transform.Rotate(RotationSpeed.x * Time.deltaTime,
			                      RotationSpeed.y * Time.deltaTime,
			                      RotationSpeed.z * Time.deltaTime,
			                      spaceSetting);
		}
	}
}
