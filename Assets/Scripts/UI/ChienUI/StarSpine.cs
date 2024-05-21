using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarSpine : MonoBehaviour
{
    [SerializeField] SkeletonAnimation ske;

    [SerializeField] float timeActive = 5f;
    [SpineAnimation] public List<string> listAnim;

    private string stringAnim;

    private void OnEnable()
    {
        PlayAnim();
        Invoke(nameof(Hide), timeActive);
    }


    private void Hide()
    {
        this.gameObject.SetActive(false);
    }

    private void PlayAnim()
    {
        if (listAnim.Count <= 0) return;
        ske.AnimationState.ClearTrack(0);
        int r = UnityEngine.Random.Range(0, listAnim.Count);
        string nameAnim = listAnim[r];
        ske.AnimationState.SetAnimation(0, nameAnim, false).TimeScale = 0.5f;
    }
}
