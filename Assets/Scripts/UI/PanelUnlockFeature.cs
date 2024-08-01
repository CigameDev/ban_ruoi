using System;
using System.Collections;
using System.Collections.Generic;
using EazyEngine.UI;
using Game02ToolEditor;
using I2.Loc;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using SpaceShip.UI;
using Spine.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelUnlockFeature : MonoBehaviour, MMEventListener<DoUnlockFeature>
{
    public UIElement container;

    public TMP_Text nameLabel;

    public Image iconFeature;
    private string _templateDisplay;
    private string _unlockFeatureId;
    public Transform lockIcon;

    private void Awake()
    {
        nameLabel.GetComponent<Localize>().OnLocalize(true);
        _templateDisplay = nameLabel.text;
        nameLabel.GetComponent<Localize>().enabled = false;
    }

    private void OnEnable()
    {
        MMEventManager.AddListener(this);
    }

    private void OnDisable()
    {
        MMEventManager.RemoveListener(this);
    }


    public DoUnlockFeature testInfo;

    [Button]
    private void TestUnlock()
    {
        OnMMEvent(testInfo);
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
            nameLabel.text = string.Format(_templateDisplay, eventType.featureName);
            iconFeature.sprite = eventType.featureIcon;
            container.show();
        }
    }

    [Button]
    public void ShakeLock(float frequency = 10f)
    {
        PrimeTween.Tween.ShakeLocalRotation(lockIcon,
            strength: new Vector3(0, 0, 30),
            frequency: 10,
            duration: 1);
    }

    [Serializable]
    public struct PanelUnlockFeatureCloseEvent
    {
        public string idFeature;
    }
}