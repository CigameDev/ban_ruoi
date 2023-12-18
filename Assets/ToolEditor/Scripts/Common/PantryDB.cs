using Game02ToolEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PantryDB : IDataManager
{
    public TableName tableName;

    public PantryDB(TableName tbName)
    {
        tableName = tbName;
    }

    public void Save<T>(T data)
    {
        string json = JsonUtility.ToJson(data);
        //GameServiceManager.Instance.ReplaceBasket(tableName, json);
    }

    public T Load<T>(T model)
    {
        model = (T)Activator.CreateInstance(typeof(T), new object[] { });
        //string json = GameServiceManager.Instance.GetData(tableName);
        //JsonUtility.FromJsonOverwrite(json, model);
        return model;
    }
}
