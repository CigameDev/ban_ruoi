using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace Game02ToolEditor
{
    [Serializable]
    public class SavedFormations
    {
        public List<FormationData> formations;
        public int curId;
    }

    [Serializable]
    public class FormationData
    {
        public int id;
        public string formation;
        public string name;
        public string imagePath;
        //public Sprite thumbnail;
        public Vector2 spacing;
        public int enemyCount;
        public string groupName;
    }
}