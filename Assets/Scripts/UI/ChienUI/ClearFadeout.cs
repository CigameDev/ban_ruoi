using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearFadeout : MonoBehaviour
{
    private CanvasGroup canvasGroup;

    private float fadeTime = 2f;
    private float time = 0f;
    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }
    private void OnEnable()
    {
        canvasGroup.alpha = 1.0f;
        time = 0;
    }

    private void Update()
    {
        time += Time.deltaTime;
        canvasGroup.alpha = (fadeTime - time) / fadeTime;

        if (time >= fadeTime)
        {
            this.gameObject.SetActive(false);
        }
    }

}
