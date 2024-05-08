using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LWItemBGFade : MonoBehaviour
{
    [SerializeField] private Image imageBg;
    [SerializeField] private float duration;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void FadeBg()
    {
        imageBg.DOFade(0f, duration);
    }

    public void StopFade()
    {
        imageBg.DOKill();
        imageBg.DOFade(1f, 0f);
    }
}
