using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using SpaceShip.SO_Data;
using UnityEngine;

namespace SpaceShip.Core
{
    [System.Serializable]
    public class BulletBehaviorSizeBiggerOverTime : BaseBulletBehavior<BulletBehaviorSizeBiggerOverTime>,
        IDatabaseUpdate
    {
        public ValueModified valueModified;
        public float timeApply = 0.1f;
        public Vector3 options = Vector3.one;
        public bool activeImmediate;

        [MinValue(0f)] public float maxValue;
        [MinValue(0f)] public float minValue;


        [MinValue(0f)] public float startValue = 1f;
        public bool relativeToStartScale;

        private Coroutine _coroutineBigger;


        protected override void OnActive()
        {
            if (activeImmediate)
            {
                StartBigger();
            }
            else
            {
                _bullet.OnShot += OnBulletShot;
            }
        }

        private void OnBulletShot()
        {
            _bullet.OnShot -= OnBulletShot;
            StartBigger();
        }

        private void StartBigger()
        {
            if (_coroutineBigger != null)
            {
                _bullet.StopCoroutine(_coroutineBigger);
            }

            _coroutineBigger = _bullet.StartCoroutine(MakeBulletBiggerOverTime());
        }

        private bool IsValueReachLimit(float currentValue, float changeValue, out float valueShouldBe)
        {
            valueShouldBe = currentValue;
            if (changeValue > 0 && currentValue >= maxValue)
            {
                valueShouldBe = maxValue;
                return true;
            }

            if (changeValue < 0 && currentValue <= minValue)
            {
                valueShouldBe = minValue;
                return true;
            }

            return false;
        }

        private void UpdateSize(float currentSize)
        {
            if (relativeToStartScale)
            {
                _bullet.transform.localScale = new Vector3(
                    options.x == 0 ? _startScale.x : (currentSize * options.x * _startScale.x),
                    options.y == 0 ? _startScale.y : (currentSize * options.y * _startScale.y),
                    options.z == 0 ? _startScale.z : (currentSize * options.z * _startScale.z)
                );
            }
            else
            {
                _bullet.transform.localScale = new Vector3(
                    options.x == 0 ? _bullet.transform.localScale.x : (currentSize * options.x),
                    options.y == 0 ? _bullet.transform.localScale.y : (currentSize * options.y),
                    options.z == 0 ? _bullet.transform.localScale.z : (currentSize * options.z)
                );
            }
        }

        private Vector3 _startScale;

        public IEnumerator MakeBulletBiggerOverTime()
        {
            yield return new WaitForEndOfFrame();
            var wait = new WaitForSeconds(timeApply);
            _startScale = _bullet.transform.localScale;
            var currentSize = startValue;
            var amountIncrease = valueModified.GetValue(startValue);
            // _bullet.transform.localScale = Vector3.one * currentSize;
            UpdateSize(currentSize);
            if (IsValueReachLimit(currentSize, amountIncrease, out currentSize))
            {
                UpdateSize(currentSize); //immediate set size and quit
                // _bullet.transform.localScale = Vector3.one * currentSize; 
                yield break;
            }

            while (true)
            {
                yield return wait;
                currentSize += amountIncrease;
                if (IsValueReachLimit(currentSize, amountIncrease, out currentSize))
                {
                    UpdateSize(currentSize);
                    _coroutineBigger = null;
                    yield break;
                }
                else
                {
                    UpdateSize(currentSize);
                }
            }
        }

        protected override void OnDeActive()
        {
            if (_coroutineBigger != null)
            {
                _bullet.StopCoroutine(_coroutineBigger);
            }

            _bullet.transform.localScale = Vector3.one;
        }

        public override IBulletBehavior Clone()
        {
            var clone = (BulletBehaviorSizeBiggerOverTime)base.Clone();
            clone.maxValue = maxValue;
            clone.minValue = minValue;
            clone.startValue = startValue;
            clone.timeApply = timeApply;
            clone.valueModified = valueModified.Clone();
            clone.options = options;
            clone.relativeToStartScale = relativeToStartScale;
            clone.activeImmediate = activeImmediate;
            return clone;
        }

        public object BuildUpgradeController(string[] configs)
        {
            var clone = (BulletBehaviorSizeBiggerOverTime)Clone();
            clone.valueModified.priority = Convert.ToInt32(configs[2]);
            if (configs.Length > 3)
            {
                clone.valueModified.modifiedType = LogicUtils.GetModType(configs[3]);
            }
            else
            {
                clone.valueModified.modifiedType = ModifiedType.PercentMulti;
            }

            clone.valueModified.value = LogicUtils.GetValueByModType(configs[1], clone.valueModified.modifiedType);
            clone.startValue = clone.valueModified.value;
            clone.maxValue = clone.startValue; //force change size immediate
            clone.minValue = clone.startValue; //force change size immediate
            return clone;
        }

        public void DoUpdate(string[] configs)
        {
            // Debug.LogError($"{GetType().Name} not support update upgrade");
            var clone = this;
            clone.valueModified.priority = Convert.ToInt32(configs[2]);
            if (configs.Length > 3)
            {
                clone.valueModified.modifiedType = LogicUtils.GetModType(configs[3]);
            }
            else
            {
                clone.valueModified.modifiedType = ModifiedType.PercentMulti;
            }

            clone.valueModified.value = LogicUtils.GetValueByModType(configs[1], clone.valueModified.modifiedType);
            clone.startValue = clone.valueModified.value;
            clone.maxValue = clone.startValue; //force change size immediate
            clone.minValue = clone.startValue; //force change size immediate
        }

        public void SetCanReload(bool canReload)
        {
            //alway can reload
        }

        public bool IsCanReload()
        {
            return true;
        }
    }
}