using com.ootii.Messages;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveStar : MonoBehaviour
{
    [SerializeField] private float moveSpeed =0.1f;
    private float scale;
    private float posX;
    [SerializeField]
    private bool isRight;
    [SerializeField] bool isCenter;

    private void Awake()
    {

        if(isCenter)
        {
            posX = 0;
            scale = 1f;
        }    
        else
        {
            scale = Random.Range(0.3f, 1f);

            if (isRight)
            {
                posX = Random.Range(1f, 2.5f);
            }
            else
            {
                posX = Random.Range(-2.5f, -1f);
            }
        }    
        transform.position = new Vector3(posX, transform.position.y, 0f);
        transform.localScale = Vector3.one * scale;

    }

    private void Update()
    {
        if (transform.position.y <= -8f) Reset();
        transform.position += Vector3.down * moveSpeed * Time.deltaTime;

    }
    private void Reset()
    {
       
        if (isCenter)
        {
            posX = 0;
            scale = 1f;
        }
        else
        {
            scale = Random.Range(0.3f, 1f);
            if (isRight)
            {
                posX = Random.Range(1f, 2.5f);
            }
            else
            {
                posX = Random.Range(-2.5f, -1f);
            }
        }    
        transform.position = new Vector3(posX, 8f, 0f);
        transform.localScale = Vector3.one * scale;
    }


}
