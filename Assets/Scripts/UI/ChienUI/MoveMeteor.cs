using com.ootii.Messages;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MoveMeteor : MonoBehaviour
{
    private float moveSpeed;
    private float scale;
    private float posX;
    [SerializeField]
    private bool isRight;
    private float dashSpeed = 1f;

    private void Awake()
    {
        moveSpeed = 0.8f;
        scale = Random.Range(0.3f, 0.7f);
        transform.localScale = Vector3.one *scale;
        if (isRight)
        {
            posX = Random.Range(2f, 3.5f);
        }
        else
        {
            posX = Random.Range(-3.5f, -2f);
        }
        transform.position = new Vector3(posX, transform.position.y, 0f);
    }
    private void Start()
    {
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
        if(transform.position.y <= -8f)Reset();
        float lastSpeed = dashSpeed * moveSpeed;
        transform.position += Vector3.down * lastSpeed *Time.deltaTime;

    }
    private void Reset()
    {
        scale = Random.Range(0.3f, 0.7f);
        if(isRight)
        {
            posX = Random.Range(2.5f, 3.5f);
        }
        else
        {
            posX = Random.Range(-3.5f, -2.5f);
        }
        transform.position = new Vector3(posX, 8f, 0f);
    }

    private void OnDestroy()
    {
        MessageDispatcher.RemoveListener(EventsMessages.CHANGE_SPEED_BG, OnChangeSpeed);

    }
}
