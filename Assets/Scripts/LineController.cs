using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineController : MonoBehaviour
{
   private LineRenderer lineRenderer;

    [SerializeField]
    private Texture[] textures;

    private int animationSteps;

    [SerializeField]
    private float fps = 30f;

    [SerializeField] private float startWidth = 0.25f;
    [SerializeField] private float endWidth = 0.25f;
    private float fpsCounter;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.startWidth = startWidth;
        lineRenderer.endWidth = endWidth;
    }

    private void Update()
    {
        //fpsCounter += Time.deltaTime;
        //if(fpsCounter >= 1f/fps)
        //{
        //    animationSteps++;
        //    if(animationSteps == textures.Length) animationSteps = 0;

        //    lineRenderer.material.SetTexture("_MainTex", textures[animationSteps]);

        //    fpsCounter = 0f;
        //}    
    }
}
