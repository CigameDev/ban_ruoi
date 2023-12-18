using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game02ToolEditor
{
    public interface IDataManager
    {
        public void Save<T>(T data);
        public T Load<T>(T model);
    }

    public enum TableName
    {
        Path,
        Wave,
        Map
    }
}

public enum DatabaseEnum
{
    json,
    pantry
}