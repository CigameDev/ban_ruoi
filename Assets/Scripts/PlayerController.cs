using UnityEngine;

public class PlayerController : MonoBehaviour
{
	private Transform player;

	public float speed;

	private bool isDragging;

	private Vector2 offset;

	private void Start()
	{
		player = base.transform;
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			offset = Camera.main.ScreenToWorldPoint(UnityEngine.Input.mousePosition) - player.position;
			isDragging = true;
		}
		else if (Input.GetMouseButtonUp(0))
		{
			offset = Vector2.zero;
			isDragging = false;
		}
		if (isDragging)
		{
			Vector2 b = (Vector2)Camera.main.ScreenToWorldPoint(UnityEngine.Input.mousePosition) - offset;
			player.position = Vector2.Lerp(player.position, b, speed * Time.deltaTime);
		}
	}
}
