using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveBG : MonoBehaviour
{
    private void Start()
    {
        Move();
    }

    private void Move()
    {
        transform.DOMoveY(-10f, 20f);
    }
}
