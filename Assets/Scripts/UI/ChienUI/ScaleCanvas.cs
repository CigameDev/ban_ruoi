using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScaleCanvas : MonoBehaviour

{
    private CanvasScaler canvasScaler;
    float width, height;
    private void Awake()
    {
        canvasScaler = GetComponent<CanvasScaler>();

    }

    private void Start()
    {

        width = Screen.width;
        height = Screen.height;
        if(width/height > 0.5625f)
        {
            canvasScaler.matchWidthOrHeight = 1;
        }   
        else if(width/height < 0.5625f)
        {
            canvasScaler.matchWidthOrHeight = 0f;
        }
    }
}
