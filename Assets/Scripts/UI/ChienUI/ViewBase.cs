using Doozy.Runtime.UIManager.Containers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ViewBase : MonoBehaviour
{
    protected UIView uiView;

    protected virtual void Awake()
    {
        uiView = GetComponent<UIView>();
    }    

    public void ShowPopup()
    {
        //this.gameObject.SetActive(true);
        uiView.Show();
    }    

    public void HidePopup()
    {
        uiView?.Hide();
    }    
}
