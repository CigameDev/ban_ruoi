using ScriptableObjectArchitecture;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NotificationButton : MonoBehaviour
{
    public GameObject imgNotification;
    public BoolVariable showNotification;

    void Start()
    {
        imgNotification.SetActive(showNotification.Value);
    }
}
