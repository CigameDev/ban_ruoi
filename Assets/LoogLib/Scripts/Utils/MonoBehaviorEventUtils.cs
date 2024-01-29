using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MonoBehaviorEventUtils : MonoBehaviour
{
    public UnityEvent eventOnAwake;
    public UnityEvent eventOnStart;
    public UnityEvent eventOnDestroy;
    public UnityEvent eventOnEnable;
    public UnityEvent eventOnDisable;

    private void Awake()
    {
        eventOnAwake?.Invoke();   
    }

    // Start is called before the first frame update
    void Start()
    {
        eventOnStart?.Invoke();   
    }

    private void OnDestroy()
    {
        eventOnDestroy?.Invoke();   
    }

    private void OnEnable()
    {
        Debug.Log("Behavior");
        eventOnEnable?.Invoke();   
    }

    private void OnDisable()
    {
        eventOnDisable?.Invoke();   
    }
}
