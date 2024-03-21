using com.ootii.Messages;
using System;
using System.Collections;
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

	private float speedCoefficient = 30f;

    private void Start()
	{
		rend = base.gameObject.GetComponent<Renderer>();
		int index = UnityEngine.Random.Range(0, 4);
		rend.material = LstMaterials[index];

        MessageDispatcher.AddListener(EventsMessages.CHANGE_SPEED_BG, OnChangeSpeed);

    }

    private void OnChangeSpeed(IMessage rMessage)
    {
		speedCoefficient = (float)(rMessage.Data);
    }

    private void Update()
	{
		float lastSpeed = speedCoefficient*speed;
		if (isRightLeft)
		{
			offset = new Vector2(Time.time * lastSpeed  + startOffset.x, 0f);
		}
		else
		{
			offset = new Vector2(0f, Time.time * lastSpeed  + startOffset.y);
		}
		rend.material.mainTextureOffset = offset;
	}

    private void OnDestroy()
    {
        MessageDispatcher.RemoveListener(EventsMessages.CHANGE_SPEED_BG, OnChangeSpeed);

    }
}
