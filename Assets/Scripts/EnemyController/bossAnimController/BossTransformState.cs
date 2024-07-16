using BehaviorDesigner.Runtime;
using Ilumisoft.VisualStateMachine;
using SpaceShip.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossTransformState : BehaviorTreeUpdateFloatShareVar
{
    public StateMachine stateMachine;

    public HealthManager healthManager;

    public string transformStateID;

    public string normalStateID;

    public List<GameObject> listModels;

    public GameObject mainModel;

    private void Start()
    {
        floatVariable = (SharedFloat)Tree.GetVariable(varName);
        healthManager.configuration.reachedThreshold += OnReachThreshold;
        healthManager.died += OnDied;
    }

    private void OnReachThreshold(float hpThreshold)
    {
        stateMachine.ForceEnterState(transformStateID);
        SetValue(hpThreshold);
    }

    private void OnDisable()
    {
        healthManager.configuration.reachedThreshold -= OnReachThreshold;
        healthManager.died -= OnDied;
    }

    private void OnDied(HealthManager manager)
    {
        mainModel.SetActive(true);
        foreach(GameObject model in listModels)
        {
            model.SetActive(false);
        }
    }
}
