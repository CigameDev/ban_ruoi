using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEditor;
using UnityEngine;
using SerializationUtility = Sirenix.Serialization.SerializationUtility;

public abstract class BaseListGameData<T> : ScriptableObject where T : BaseGameData
{
#if UNITY_EDITOR
    protected abstract List<T> Data { get; }


    [FoldoutGroup("Edit Helper")]
    [PropertyOrder(1)][ShowInInspector][LabelText(text:"Type ID or Name to search")]
    private string find;

    private bool IsHasResultMessage => !string.IsNullOrWhiteSpace(resultMessage);
    
    [FoldoutGroup("Edit Helper")]
    [ShowIf("@IsHasResultMessage")] 
    private string resultMessage;
    
    [FoldoutGroup("Edit Helper")]
    [Button(ButtonSizes.Large)]
    [PropertyOrder(2)]
    private void FindDataEdit()
    {
        if (string.IsNullOrWhiteSpace(find))
        {
            editData = null;
            return;
        }

        find = find.ToLower();
        var found = Data.FirstOrDefault(x =>
            x.id.ToString().ToLower().IndexOf(find, StringComparison.Ordinal) >= 0 ||
            x.name.ToLower().IndexOf(find, StringComparison.Ordinal) >= 0);
        if (found != null)
        {
            editData = (T)SerializationUtility.CreateCopy(found);
            Debug.Log("Found Data to Edit");
            resultMessage = "Found Data to Edit";
        }
        else
        {
            editData = null;
            Debug.Log("Not Found Data to Edit");
            resultMessage = "Not Found Data to Edit";
        }
    }

    [FoldoutGroup("Edit Helper")]
    [Button(ButtonSizes.Gigantic)]
    private void Save()
    {
        if (editData != null)
        {
            var target = Data.FirstOrDefault(x => x.id == editData.id);
            if (target != null)
            {
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(editData), target);
                Debug.Log($"Update Data {editData.id}");
                resultMessage = $"Update Data {editData.id}";
            }
            else
            {
                Data.Add(editData);
                Debug.Log($"Add New Data {editData.id}");
                resultMessage =$"Add New Data {editData.id}";
            }
            // editData = null;
            EditorUtility.SetDirty(this);
            AssetDatabase.Refresh();
            AssetDatabase.SaveAssets();
        }
    }


    // private bool IsHaveAbilityEdit => editData != null && editData.id != 0;
    [FoldoutGroup("Edit Helper")] [ShowInInspector]  [PropertyOrder(5)] [HideLabel]//[ShowIf("@IsHaveAbilityEdit")]
    private T editData;
#endif
}

[System.Serializable]
public abstract class BaseGameData
{
    public int id;
    public string name;
}