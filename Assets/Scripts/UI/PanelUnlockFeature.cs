using System;
using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using Game02ToolEditor;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using SpaceShip.UI;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelUnlockFeature : MonoBehaviour,MMEventListener<DoUnlockFeature>
{
    public UIElement container;

    public TMP_Text nameLabel;

    public Image iconFeature;
    private string _unlockFeatureId;
    private void Awake()
    {
    }

    private void OnEnable()
    {
        MMEventManager.AddListener(this);
    }

    private void OnDisable()
    {
        MMEventManager.RemoveListener(this);
    }


    public void OnPanelClosed()
    {
        MMEventManager.TriggerEvent(new PanelUnlockFeatureCloseEvent()
        {
            idFeature = _unlockFeatureId
        });
    }
    public void OnMMEvent(DoUnlockFeature eventType)
    {
        if (eventType.usePanelUnlock)
        {
            _unlockFeatureId = eventType.idFeature;
            nameLabel.text  = $"<color=yellow>{eventType.idFeature}</color> Unlocked";
            iconFeature.sprite = eventType.featureIcon;
            container.show();
        }
    }

    [Serializable]
    public struct PanelUnlockFeatureCloseEvent
    {
        public string idFeature;
    }
}

