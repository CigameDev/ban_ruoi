using com.ootii.Messages;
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
    private float speedCoefficient = 20f;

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
    }

    private void OnChangeSpeed(IMessage rMessage)
    {
        speedCoefficient = (float)(rMessage.Data);
    }

    private void Update()
    {
        if(transform.position.y <= -8f)Reset();
        float lastSpeed = speedCoefficient * moveSpeed;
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
