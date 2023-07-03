using UnityEngine;

public class ShakeCamera : MonoBehaviour
{
	public Vector2 velocity;

	public float smoothTimeX;

	public float smoothTimeY;

	public Transform cam;

	public float shakeTimer;

	private float shakeAmount;

	private void OnEnable()
	{
		shakeTimer = -1f;
	}

	private void FixedUpdate()
	{
		Vector3 position = cam.position;
		float num = Mathf.SmoothDamp(position.x, 0f, ref velocity.x, smoothTimeX);
		Vector3 position2 = cam.position;
		float num2 = Mathf.SmoothDamp(position2.y, 0f, ref velocity.y, smoothTimeY);
		Transform transform = cam;
		float x = num;
		float y = num2;
		Vector3 position3 = cam.position;
		transform.position = new Vector3(x, y, position3.z);
	}

	public void Update()
	{
		if (shakeTimer >= 0f)
		{
			Vector2 vector = UnityEngine.Random.insideUnitCircle * shakeAmount;
			Transform transform = cam;
			Vector3 position = cam.position;
			float x = position.x + vector.x;
			Vector3 position2 = cam.position;
			float y = position2.y + vector.y;
			Vector3 position3 = cam.position;
			transform.position = new Vector3(x, y, position3.z);
			shakeTimer -= Time.deltaTime;
		}
	}

	public void Shake(float shakePwr, float shakeDur)
	{
		shakeAmount = shakePwr;
		shakeTimer = shakeDur;
	}
}
