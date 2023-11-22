using com.ootii.Messages;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Game02ToolEditor
{
    public class PathToolEdior : MonoBehaviour
    {
        public float res = 0.2f;
        //Has to be at least 4 points
        public Transform[] controlPointsList;
        //Are we making a line or a loop?
        public bool isLooping = true;

        public int loopToPoint;

        public bool isFlip = true;

        public LineRenderer lineRenderer;

        public RectTransform pathGridUI;

        public GameObject pointPrefab;

        public UnityEvent<object> PointMovedAction;

        public bool editMode = true;

        public int pathIndex;

        public float offsetX = 0f;

        public float offsetY = 0f;

        private PathData _path;

        private void Start()
        {
            EventDispatcher.RegisterListener(EventMessages.ON_POINT_MOVED, PointMovedAction);
            SetPoints();
            RenderCatmullRomSpline();
        }

        //Display without having to press play
        void OnDrawGizmos()
        {
            Gizmos.color = Color.white;

            //Draw the Catmull-Rom spline between the points
            for (int i = 0; i < controlPointsList.Length; i++)
            {
                //Cant draw between the endpoints
                //Neither do we need to draw from the second to the last endpoint
                //...if we are not making a looping line
                if ((i == 0 || i == controlPointsList.Length - 2 || i == controlPointsList.Length - 1) && !isLooping)
                {
                    continue;
                }
                if (i == 0 || (isLooping && i == controlPointsList.Length - 1)) continue;
                DisplayCatmullRomSpline(i);
            }
        }

        //Display a spline between 2 points derived with the Catmull-Rom spline algorithm
        void DisplayCatmullRomSpline(int pos)
        {
            //The 4 points we need to form a spline between p1 and p2
            Vector3 p0 = controlPointsList[ClampListPos(pos - 1)].position;
            Vector3 p1 = controlPointsList[pos].position;
            Vector3 p2 = controlPointsList[ClampListPos(pos + 1)].position;
            Vector3 p3 = controlPointsList[ClampListPos(pos + 2)].position;

            //The start position of the line
            Vector3 lastPos = p1;

            //The spline's resolution
            //Make sure it's is adding up to 1, so 0.3 will give a gap, but 0.2 will work
            float resolution = res;

            //How many times should we loop?
            int loops = Mathf.FloorToInt(1f / resolution);

            for (int i = 1; i <= loops; i++)
            {
                //Which t position are we at?
                float t = i * resolution;

                //Find the coordinate between the end points with a Catmull-Rom spline
                Vector3 newPos = GetCatmullRomPosition(t, p0, p1, p2, p3);

                //Draw this line segment
                Gizmos.color = Color.red;
                Gizmos.DrawLine(lastPos, newPos);

                //Save this pos so we can draw the next line segment
                lastPos = newPos;
            }
        }

        void RenderCatmullRomSpline()
        {

            var points = new List<Vector3>();
            for (int j = 0; j < controlPointsList.Length; j++)
            {
                //Cant draw between the endpoints
                //Neither do we need to draw from the second to the last endpoint
                //...if we are not making a looping line
                if ((j == 0 || j == controlPointsList.Length - 2 || j == controlPointsList.Length - 1) && !isLooping)
                {
                    continue;
                }
                if (j == 0 || (isLooping && j == controlPointsList.Length - 1)) continue;
                //The 4 points we need to form a spline between p1 and p2
                Vector3 p0 = controlPointsList[ClampListPos(j - 1)].position;
                Vector3 p1 = controlPointsList[j].position;
                Vector3 p2 = controlPointsList[ClampListPos(j + 1)].position;
                Vector3 p3 = controlPointsList[ClampListPos(j + 2)].position;

                //The spline's resolution
                //Make sure it's is adding up to 1, so 0.3 will give a gap, but 0.2 will work
                float resolution = res;

                //How many times should we loop?
                int loops = Mathf.FloorToInt(1f / resolution);

                for (int i = 1; i <= loops; i++)
                {
                    //Which t position are we at?
                    float t = i * resolution;

                    //Find the coordinate between the end points with a Catmull-Rom spline
                    Vector3 newPos = GetCatmullRomPosition(t, p0, p1, p2, p3);
                    //Draw this line segment
                    //lineRenderer.SetPosition(i, newPos);
                    points.Add(newPos);
                    //Save this pos so we can draw the next line segment
                }

            }
            lineRenderer.positionCount = points.Count;
            lineRenderer.SetPositions(points.ToArray());
        }

        //Clamp the list positions to allow looping
        int ClampListPos(int pos)
        {
            if (pos < 0)
            {
                pos = controlPointsList.Length - 1;
            }

            if (pos > controlPointsList.Length)
            {
                pos = 1;
            }
            else if (pos > controlPointsList.Length - 2)
            {
                if (!isLooping)
                {
                    pos = controlPointsList.Length - 1;
                }
                else
                {
                    pos = (loopToPoint < controlPointsList.Length - 2) && (loopToPoint > 0) ? loopToPoint : 1;
                }
            }

            return pos;
        }

        //Returns a position between 4 Vector3 with Catmull-Rom spline algorithm
        //http://www.iquilezles.org/www/articles/minispline/minispline.htm
        Vector3 GetCatmullRomPosition(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
        {
            //The coefficients of the cubic polynomial (except the 0.5f * which I added later for performance)
            Vector3 a = 2f * p1;
            Vector3 b = p2 - p0;
            Vector3 c = 2f * p0 - 5f * p1 + 4f * p2 - p3;
            Vector3 d = -p0 + 3f * p1 - 3f * p2 + p3;

            //The cubic polynomial: a + b * t + c * t^2 + d * t^3
            Vector3 pos = 0.5f * (a + (b * t) + (c * t * t) + (d * t * t * t));

            return pos;
        }

        void SetPoints()
        {
            if (!editMode) return;
            for (int i = 0; i < controlPointsList.Length; i++)
            {
                var point = controlPointsList[i].GetComponent<Point>();
                point.SetNumber(i);
                point.PointMoved.RemoveAllListeners();
                if (i == 1)
                {
                    point.isSecond = true;
                    point.SecondMoved.RemoveListener(SecondPointMoved);
                    point.SecondMoved.AddListener(SecondPointMoved);
                }
                else if (i == controlPointsList.Length - 2)
                {
                    point.isNearEnd = true;
                    point.NearEndMoved.RemoveListener(NearEndPointMoved);
                    point.NearEndMoved.AddListener(NearEndPointMoved);
                }
                else
                {
                    point.PointMoved.AddListener(PointMoved);
                    point.Reset();
                }
            }
        }

        void SetPointsOnWaveEditor()
        {
            for (int i = 0; i < controlPointsList.Length; i++)
            {
                if (i == 0 || i == controlPointsList.Length - 1) continue;
                var point = controlPointsList[i].GetComponent<Point>();
                point.isLock = true;
                point.SetNumber(pathIndex);
                if (i == 1)
                {
                    point.isSecond = true;
                    
                }
                else if (i == controlPointsList.Length - 2)
                {
                    point.isNearEnd = true;
                    point.AddArrow(point.transform.position, controlPointsList[i - 1].transform.position);
                }
                else
                {
                    point.HidePoint();
                }
            }
        }

        void SecondPointMoved(Vector3 pos)
        {
            var firstPoint = controlPointsList[0].GetComponent<Point>();
            firstPoint.UpdatePos(pos);
        }

        void NearEndPointMoved(Vector3 pos)
        {
            var lastPoint = controlPointsList[controlPointsList.Length - 1].GetComponent<Point>();
            lastPoint.UpdatePos(pos);
        }

        void PointMoved(Vector3 pos)
        {
            RenderCatmullRomSpline();
            var relativePos = pathGridUI.transform.InverseTransformPoint(pos);
            // calculate relative position to real position on camera size 5
            var scaleRatio = pathGridUI.rect.height / 10;
            var savedPos = new Vector3(relativePos.x / scaleRatio, relativePos.y / scaleRatio, 0f);
            //Debug.Log($"ratio {scaleRatio} postion {new Vector3(relativePos.x / scaleRatio, relativePos.y / scaleRatio, 0f)}");
            EventDispatcher.TriggerEvent(EventMessages.ON_POINT_MOVED, controlPointsList);
        }

        public void AddPoint(float x = 0f, float y = 0f)
        {
            var randomY = string.IsNullOrEmpty(y.ToString())?UnityEngine.Random.Range(-5, 5):y;
            var randomX = string.IsNullOrEmpty(x.ToString()) ? UnityEngine.Random.Range(-3, 3):x;
            var newPoint = Instantiate(pointPrefab);
            newPoint.transform.position = new Vector3(randomX, randomY, 0);
            newPoint.transform.SetParent(gameObject.transform);
            System.Array.Resize(ref controlPointsList, controlPointsList.Length + 1);
            controlPointsList[controlPointsList.Length - 1] = controlPointsList[controlPointsList.Length - 2];
            controlPointsList[controlPointsList.Length - 2] = newPoint.transform;
            //newPoint.GetComponent<Point>().SetNumber(controlPointsList.Length - 2);
            /*if (newPoint.TryGetComponent(out Point point))
            {
                point.SetNumber(controlPointsList.Length - 2);
            }*/
            if (editMode)
            {
                SetPoints();
            } else
            {
                SetPointsOnWaveEditor();
            }
            RenderCatmullRomSpline();
            EventDispatcher.TriggerEvent(EventMessages.ON_POINT_MOVED, controlPointsList);
        }

        public void FlipPath()
        {
            for (int i = 0; i < controlPointsList.Length; i++)
            {
                var oldPos = controlPointsList[i].transform.position;
                controlPointsList[i].transform.position = new Vector3(-1 * oldPos.x, oldPos.y, oldPos.z);
            }
            SetPoints();
            RenderCatmullRomSpline();
            EventDispatcher.TriggerEvent(EventMessages.ON_POINT_MOVED, controlPointsList);
        }

        public void RemovePoint(int index)
        {
            List<Transform> list = new List<Transform>(controlPointsList);
            Destroy(controlPointsList[index + 1].gameObject);
            list.RemoveAt(index + 1);
            controlPointsList = list.ToArray();
            SetPoints();
            RenderCatmullRomSpline();
        }

        public void SetPathfromUI(List<PointData> points, bool isLoop = false, int loopStartIndex = 0)
        {
            ClearPath();
            isLooping = isLoop;
            loopToPoint = loopStartIndex;
            for (int i = 0; i < points.Count; i++)
            {
                var point = points[i];
                var pos = point.position;
                var x = pos.x + offsetX;
                var y = pos.y + offsetY;
                AddPoint(x, y);
            }

            
        }

        public void ClearPath()
        {
            isLooping = false;
            loopToPoint = 0;
            List<Transform> list = new List<Transform>(controlPointsList);
            for (int i = 0; i < controlPointsList.Length; i++)
            {
                if (i == 0 || i == controlPointsList.Length - 1) continue;
                Destroy(list[i].gameObject);
            }
            list.RemoveRange(1, controlPointsList.Length - 2);
            controlPointsList = list.ToArray();
            lineRenderer.positionCount = 0;
        }

        public void EnableLoop(bool enable, int loopStartIndex)
        {
            if (enable == true && loopStartIndex >= controlPointsList.Length - 2)
            {
                isLooping = false;
                RenderCatmullRomSpline();
                return;
            }
            isLooping = enable;
            loopToPoint = loopStartIndex;
            RenderCatmullRomSpline();
        }

        public void PointPositionChanged(PointData pointData)
        {
            var point = controlPointsList[pointData.index + 1];
            point.position = pointData.position;
            RenderCatmullRomSpline();
        }

        public List<Vector3> GetLinePointsByIndex(int index)
        {
            var points = new List<Vector3>();
            var t = 1f / res;
            for(var i = index*t; i < (index + 1)*t; i++)
            {
                if (i >= lineRenderer.positionCount) break;
                points.Add(lineRenderer.GetPosition((int)i));
            }
            return points;
        }

        public void SetLineColor(Color color)
        {
            lineRenderer.material.color = color;
        }

        public void SetPathData(PathData path, float offset, float offset_Y)
        {
            editMode = false;
            offsetX = offset;
            offsetY = offset_Y;
            _path = path;
        }

        public PathData GetPathData()
        {
            return _path;
        }

        public void SetPathHandle(bool on)
        {
            for (int i = 0; i < controlPointsList.Length; i++)
            {
                var point = controlPointsList[i].GetComponent<Point>();
                if (i == 1)
                {
                    point.isSecond = true;
                    point.isPathHandle = on;
                    point.isLock = !on;
                    if (on)
                    {
                        point.SecondMoved.RemoveListener(SecondPointMoved);
                        point.SecondMoved.AddListener(SecondPointMoved);
                        point.PathMoved.AddListener(HandlePathMoved);
                    } else
                    {
                        point.SecondMoved.RemoveAllListeners();
                        point.PathMoved.RemoveAllListeners();
                    }
                    
                    break;
                }
            }
        }

        public void HandlePathMoved(Vector3 lastPos, Vector3 curPos)
        {
            var offset = curPos - lastPos;
            List<Vector3> points = new();
            for (int i = 0; i < controlPointsList.Length; i++)
            {
                if (i == 0) continue;
                if (i == 1)
                {
                    points.Add(controlPointsList[i].position);
                    continue;
                }
                var point = controlPointsList[i].GetComponent<Point>();
                point.UpdatePos(point.transform.position + offset);
                points.Add(point.transform.position);
            }
            RenderCatmullRomSpline();
            var toolData = new Tuple<int, Transform[]>(pathIndex, controlPointsList);
            MessageDispatcher.SendMessage(this, EventMessages.ON_EDIT_WAVE_PATH_MOVED, toolData, 0F);
        }
    }
}