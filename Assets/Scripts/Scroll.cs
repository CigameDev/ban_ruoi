using com.ootii.Messages;
using DG.Tweening;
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

	private float dashSpeed = GameConst.MAX_SPEED_BG;

    private void Start()
	{
		rend = base.gameObject.GetComponent<Renderer>();
		int index = UnityEngine.Random.Range(0, 4);
		rend.material = LstMaterials[index];

        MessageDispatcher.AddListener(EventsMessages.CHANGE_SPEED_BG, OnChangeSpeed);
        DOTween.To(x => { dashSpeed = x; }, 1f, GameConst.MAX_SPEED_BG, 3f);

    }

    private void OnChangeSpeed(IMessage rMessage)
    {
        float curSpeed = dashSpeed;
        float targetSpeed = (float)(rMessage.Data);
        DOTween.To(x => { dashSpeed = x; }, curSpeed, targetSpeed, 2f);
    }

    private void Update()
	{
		float lastSpeed = dashSpeed*speed;
		if (isRightLeft)
		{
			offset += new Vector2(Time.deltaTime * lastSpeed  + startOffset.x, 0f);
		}
		else
		{
			offset += new Vector2(0f, Time.deltaTime * lastSpeed  + startOffset.y);
		}
		rend.material.mainTextureOffset = offset;
	}

    private void OnDestroy()
    {
        MessageDispatcher.RemoveListener(EventsMessages.CHANGE_SPEED_BG, OnChangeSpeed);

    }
}
