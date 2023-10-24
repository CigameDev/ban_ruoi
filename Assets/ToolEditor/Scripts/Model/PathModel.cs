using System.Collections.Generic;
using UnityEngine;
using System;

namespace Game02ToolEditor
{
    [Serializable]
    public class SavedPaths
    {
        public List<PathData> paths;
        public int curId;
    }

    [Serializable]
    public class PathData
    {
        public int id;
        public List<PointData> points;
        public bool isLoop;
        public int loopStartIndex;
        public float loopSpeed;
        public string name;
        public string imagePath;
        public Sprite thumbnail;
        public float totalTime;
        public float totalLoopTime;
    }

    [Serializable]

    public class PointData
    {
        public Vector3 position;
        public float speed;
        public float realSpeed;
        public int index;
        public List<Vector3> segments;
        public PointData(Vector3 pos, float sp, int i)
        {
            position = pos;
            speed = sp;
            index = i;
        }

        public void UpdateSegments(List<Vector3> s)
        {
            segments = s;
        }

        public void UpdatePosition(Vector3 p)
        {
            position = p;
        }

        public void UpdateRealSpeed(float s)
        {
            realSpeed = s;
        }
    }
}