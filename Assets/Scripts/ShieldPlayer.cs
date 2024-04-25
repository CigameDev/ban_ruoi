using com.ootii.Messages;
using SpaceShip.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShieldPlayer : MonoBehaviour
{
    [SerializeField] GameObject visualShield;

    public bool shield { get; set; } = false;
    public bool isActivated {  get; set; }= false;

    private Coroutine coroutineShield;

    private void OnEnable()
    {
        if(Manager.Instance.saveData.canRevive == false)
        {
            if(GameServiceManager.Instance.isResumeGame == false)
            {
                StartCoroutine(IEShieldRevive());
            }
        }
        else
        {
            StartShield();
        }    
    }
    private void Start()
    {
        MessageDispatcher.AddListener(EventsMessages.ACTIVATE_SHIELD, OnShield);
        MessageDispatcher.AddListener(EventsMessages.UN_ACTIVATE_SHIELD, OffShield);
    }

    private void OffShield(IMessage rMessage)
    {
        StopShield();
    }

    private void OnShield(IMessage rMessage)
    {
        StartShield();
    }
    private void OnDisable()
    {
        StopShield();
    }
    private void OnDestroy()
    {
        MessageDispatcher.RemoveListener(EventsMessages.ACTIVATE_SHIELD, OnShield);
        MessageDispatcher.RemoveListener(EventsMessages.UN_ACTIVATE_SHIELD, OffShield);
    }
    public void ShowShield()
    {
        visualShield.SetActive(true);
        shield = true;
    }    
    public void HideShield()
    {
        visualShield.SetActive(false);
        shield = false;
    }

    private IEnumerator IEShield(float timeDelay =1f)
    {

        yield return new WaitForSeconds(timeDelay);

        while (true)
        {
            ShowShield();
            yield return new WaitForSeconds(Manager.Instance.timeActiveShield);
            HideShield();
            yield return new WaitForSeconds(Manager.Instance.timeCooldownShield);
        }
    }

    private IEnumerator IEShieldRevive()
    {
        Time.timeScale = 0.5f;
        ShowShield();
        yield return new WaitForSecondsRealtime(2f);
        HideShield() ;
        Time.timeScale = 1f;

        StartShield();
    }    

    private void StartShield()
    {
        if (!Manager.Instance.planeHasShield) return;
        if(coroutineShield != null)
        {
            StopCoroutine(coroutineShield);
            coroutineShield = null;
        }    
        coroutineShield = StartCoroutine(IEShield());
    }    
    private void StopShield()
    {
        if (!Manager.Instance.planeHasShield) return;

        if (coroutineShield != null)
        {
            StopCoroutine(coroutineShield);
            coroutineShield = null;
        }
        HideShield();
    }    

}
