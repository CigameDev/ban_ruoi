using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

namespace SpaceShip.Core
{
    public class LineRenderUpdatePoints : MonoBehaviour, IChangeActive
    {
        public Transform[] points;
        public LineRenderer line;
        private Vector3[] posArray = new Vector3[100];
        public List<DistanceAndTilingConfig> distanceAndTilingConfigs;
        public float randomMin;
        public float randomMax;
        public bool startActive;
        [SerializeField] private bool _active;
        private DistanceAndTilingConfig _matchConfig;
        private float _totalDistance;
        public float timeUpdatePoint;
        private float _accumTimeUpdate;
        public string mat_prop_name = "_MainTex1_ST";
        public string Mat_Prop_Name => string.IsNullOrWhiteSpace(mat_prop_name) ? "_MainTex1_ST" : mat_prop_name;
        public bool notUpdatePoint = false;
        public bool notUpdateTiling = false;
        public float minOffSet = 0f;
        public float maxOffSet = 1f;
        
        // private Material _runtimeMat;
        //
        // public Material RuntimeMat
        // {
        //     get
        //     {
        //         if (_runtimeMat == null)
        //         {
        //             Material newMaterial = Instantiate(line.material); // Tạo một bản copy của Material
        //             line.material = newMaterial;
        //             _runtimeMat = newMaterial;
        //         }
        //
        //         return _runtimeMat;
        //     }
        // }

        private bool Active
        {
            get { return _active; }
            set
            {
                line.gameObject.SetActive(value);
                _active = value;
            }
        }

        private void Awake()
        {
            // line.positionCount = posArray.Length;
            // UpdatePointToLine();
        }

        private void OnValidate()
        {
            Active = startActive;
        }

        private void OnDisable()
        {
        }

        private void OnEnable()
        {
            SetOffSet(line);
        }

        private void Update()
        {
            // _active = startActive;
            if (Active)
            {
                UpdateShowLine();
            }
        }

        private void UpdateShowLine()
        {
            _totalDistance = Vector2.Distance(points[0].position, points[^1].position);
            _matchConfig = SelectConfigBasedOnDistance(distanceAndTilingConfigs, _totalDistance);
            // MakeThunderSimulator();
            _accumTimeUpdate += Time.deltaTime;
            if (IsNeedUpdate())
            {
                _accumTimeUpdate = 0;
                _lastPosStart = points[0].transform.position;
                _lastPosEnd = points[^1].transform.position;
                if (!notUpdatePoint)
                {
                    MakeThunderSimulator2();
                }

                if (!notUpdateTiling)
                {
                    CheckAdjustTiling();
                }
            }
            // UpdatePointToLine();
        }

        private Vector3 _lastPosStart;
        private Vector3 _lastPosEnd;

        private bool IsNeedUpdate()
        {
            return _accumTimeUpdate >= timeUpdatePoint
                   || Vector3.SqrMagnitude(points[0].transform.position - _lastPosStart) > Mathf.Pow(0.1f, 2)
                   || Vector3.SqrMagnitude(points[^1].transform.position - _lastPosEnd) > Mathf.Pow(0.1f, 2)
                ;
        }

        private void CheckAdjustTiling()
        {
            // RuntimeMat.SetTextureScale(Mat_Prop_Name, new Vector2(_matchConfig.GetScaleDepend(_totalDistance), 1));
            // RuntimeMat.mainTextureScale = new Vector2(_matchConfig.GetScaleDepend(_totalDistance),1f);
            SetLineRendererTiling(line, _matchConfig.GetTilingActual(_totalDistance, line.positionCount));
        }

        public DistanceAndTilingConfig SelectConfigBasedOnDistance(List<DistanceAndTilingConfig> configs,
            float distance)
        {
            if (configs == null || configs.Count == 0)
            {
                return null;
            }
            foreach (var config in configs)
            {
                if (distance <= config.maxDistance)
                {
                    return config;
                }
            }

            // If none of the configs matches, return the config with the highest maxDistance:
            return configs[configs.Count - 1];
        }

        void SetLineRendererTiling(LineRenderer lineRenderer, Vector2 tiling)
        {
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            lineRenderer.GetPropertyBlock(block);
            var v = block.GetVector(Mat_Prop_Name);
            block.SetVector(Mat_Prop_Name, new Vector4(tiling.x, tiling.y, v.z, v.w));
            lineRenderer.SetPropertyBlock(block);
        }


        void SetOffSet(LineRenderer lineRenderer)
        {
            if (minOffSet == 0 && maxOffSet == 0) return;
            var mat = lineRenderer.material;
            MaterialPropertyBlock block = new MaterialPropertyBlock();
            lineRenderer.GetPropertyBlock(block);
            var v = block.GetVector(Mat_Prop_Name);
            block.SetVector(Mat_Prop_Name, new Vector4(v.x, v.y, Random.Range(minOffSet, maxOffSet), 0));
            lineRenderer.SetPropertyBlock(block);
        }

        public float CalculateTotalDistance(Vector3[] vecArray)
        {
            float totalDistance = 0;
            totalDistance += Vector3.Distance(vecArray[0], vecArray[^1]);
            return totalDistance;
        }

        private void UpdatePointToLine()
        {
            var i = 0;
            posArray[i++] = points[0].transform.position;
            for (; i < posArray.Length; i++)
            {
                if (points[i].gameObject.activeSelf)
                {
                    posArray[i] = points[i].position;
                }
                else
                {
                    break;
                }
            }

            if (i < points.Length)
            {
                posArray[i] = points[^1].transform.position;
            }

            line.positionCount = i + 1;
            line.SetPositions(posArray.Take(i + 1).ToArray());
        }

        public void MakeActive()
        {
            Active = true;
            _accumTimeUpdate = timeUpdatePoint;
            UpdateShowLine();
        }

        public float rateChangedSide = 0.3f;

        private void MakeThunderSimulator2()
        {
            if (points == null || points.Length < 2) return;

            var totalExtraPoint = _matchConfig.GetPointExtra(_totalDistance);


            var vDirection = (points[^1].transform.position - points[0].transform.position).normalized;
            var perDirection = new Vector3(-vDirection.x, vDirection.y, 0);
            posArray[0] = points[0].position;
            var i = 1;
            if (totalExtraPoint > 0)
            {
                var spaceDistance = _totalDistance / (1 + totalExtraPoint);
                var side = Random.Range(0, 2) == 0 ? 1 : -1;
                for (; i < (1 + totalExtraPoint); i++)
                {
                    if (Random.Range(0f, 1f) <= rateChangedSide)
                    {
                        side *= -1;
                    }

                    posArray[i] = (posArray[0] + vDirection * (spaceDistance * i))
                                  + (side * perDirection * Random.Range(randomMin, randomMax))
                        ;
                    // points[i].gameObject.SetActive(true);
                }
            }

            posArray[i] = points[^1].position;
            line.positionCount = i + 1;
            for (int j = 0; j < (i + 1); j++)
            {
                line.SetPosition(j, posArray[j]);
            }
        }

        private void MakeThunderSimulator()
        {
            if (points == null || points.Length < 2) return;

            var totalExtraPoint = _matchConfig.GetPointExtra(_totalDistance);


            var vDirection = (points[^1].transform.position - points[0].transform.position).normalized;
            var perDirection = new Vector3(-vDirection.x, vDirection.y, 0);
            var i = 1;
            if (totalExtraPoint > 0)
            {
                var firstPoint = points[0].position;
                var spaceDistance = _totalDistance / (1 + totalExtraPoint);
                for (; i < (1 + totalExtraPoint); i++)
                {
                    points[i].transform.position = (firstPoint + vDirection * (spaceDistance * i))
                                                   + (perDirection * Random.Range(randomMin, randomMax))
                        ;
                    points[i].gameObject.SetActive(true);
                }
            }

            for (; i < (points.Length - 1); i++)
            {
                points[i].gameObject.SetActive(false);
            }
        }
    }


    [System.Serializable]
    public class DistanceAndTilingConfig
    {
        public float maxDistance;
        public Vector2 tiling;
        public int numberExtraPoint;

        public Vector2 GetTilingActual(float actualDistance, int linePositionCount)
        {
            // var space = Mathf.Max(1, linePositionCount - 1);
            // return new Vector2(Random.Range(0, 0.15f) + tiling.x * actualDistance / maxDistance, tiling.y);
            // return new Vector2( tiling.x * (actualDistance/space) / maxDistance, tiling.y);
            // return new Vector2( tiling.x * actualDistance / maxDistance, tiling.y);
            // Debug.Log($"GetTilingActual {actualDistance}/{maxDistance}/{(tiling.x *  actualDistance/maxDistance)}");
            return new Vector2(tiling.x * actualDistance / maxDistance, tiling.y);
        }

        public float GetScaleDepend(float actualDistance)
        {
            return actualDistance * tiling.x;
        }

        public int GetPointExtra(float actualDistance)
        {
            return (int)(numberExtraPoint * actualDistance / maxDistance);
        }
    }
}