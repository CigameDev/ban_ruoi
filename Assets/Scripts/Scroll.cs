using System.Collections.Generic;
using UnityEngine;

public class Scroll : MonoBehaviour
{
	public float speed;

	public Renderer rend;

	public bool isRightLeft;

	public List<Material> LstMaterials;

	private Vector2 offset;

	public Vector2 startOffset;

	private void Start()
	{
		rend = base.gameObject.GetComponent<Renderer>();
		int index = UnityEngine.Random.Range(0, 4);
		rend.material = LstMaterials[index];
	}

	private void Update()
	{
		if (isRightLeft)
		{
			offset = new Vector2(Time.time * speed + startOffset.x, 0f);
		}
		else
		{
			offset = new Vector2(0f, Time.time * speed + startOffset.y);
		}
		rend.material.mainTextureOffset = offset;
	}
}
