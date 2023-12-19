using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraView : MonoBehaviour
{
    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
        float Sheight = Screen.height / 1920f;
        float Swidth = Screen.width / 1080f;
        cam.orthographicSize = 5 * (Sheight / Swidth);
    }
}