using AudioManager;
using Doozy.Runtime.UIManager.Containers;
using SpaceShip.Audio;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ViewBase : MonoBehaviour
{
    protected UIView uiView;
    [SerializeField] protected bool isSoundPopupFx;

    protected virtual void Awake()
    {
        uiView = GetComponent<UIView>();
    }    

    public void ShowPopup()
    {
        if(isSoundPopupFx)
        {
            SoundManager.FastPlaySound(AudioConstant.POPUP_SFX);
        }
        uiView.Show();
    }    
    
    public void HidePopup()
    {
        uiView?.Hide();
    }

    public virtual void OnCompleteShow()
    {
        //Event OnvisibleCallback
    }

    public virtual void OnCompleteHide()
    {
        //Event OnHiddenCallback
    }

    public virtual void OnStartShow()
    {
        //Event OnShowCallback
    }    

    public virtual void OnStartHide()
    {
        //Event OnHideCallback
    }

    public void ShowNormal()
    {
        this.gameObject.SetActive(true);
    }
    public void HideNormal()
    {
        this.gameObject.SetActive(false);
    }
}
