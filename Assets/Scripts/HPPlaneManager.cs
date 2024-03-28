using DG.Tweening;
using Sirenix.Serialization;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HPPlaneManager : MonoBehaviour
{
    private PlaneController planeController;
    private Coroutine coroutine;
    [SerializeField] GameObject gameObjectHP;
    [SerializeField] GameObject gameObjectHPWeak;

    private void Awake()
    {
        OnStart();

    }
    private void OnEnable()
    {
        //if(coroutine != null)
        //{
        //    StopCoroutine(coroutine);
        //    coroutine = null;
        //}
        //coroutine = StartCoroutine(IEHide());
    }

    private void OnStart()
    {
        ShowHPStrong(true);
        SetValueHealthBar(1f);
    }    

    private void ShowHPStrong(bool isStrong)
    {
        gameObjectHP.SetActive(isStrong);
        gameObjectHPWeak.SetActive(!isStrong);
    }
    public void SetValueHealthBar(float percentHP)
    {
        if (percentHP <= 0) percentHP = 0;

        if(percentHP >= 0.15f)
        {
            ShowHPStrong(true);
            gameObjectHP.transform.DOScaleX(percentHP, 0.1f).SetEase(Ease.OutQuad);
        }
        else
        {
            ShowHPStrong(false);
            gameObjectHPWeak.transform.DOScaleX(percentHP, 0.1f).SetEase(Ease.OutQuad);
        }
    }    

    private IEnumerator IEHide()
    {
        yield return new WaitForSeconds(1.5f);
        gameObject.SetActive(false);
    }    
    public void Show()
    {
        this.gameObject.SetActive(true);
    }    
    public void Hide()
    {
        this.gameObject.SetActive(false);
    }    
}
