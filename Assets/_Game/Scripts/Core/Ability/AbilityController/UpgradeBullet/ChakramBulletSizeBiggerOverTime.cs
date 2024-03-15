using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using SpaceShip.Core;
using UnityEngine;

namespace SpaceShip.Core
{
	
	
	[System.Serializable]
	public class ChakramBulletSizeBiggerOverTime : BaseBulletBehavior<ChakramBulletSizeBiggerOverTime>
	{
	    public ValueModified valueModified;
	    public Vector3 options = Vector3.one;
	
	    [MinValue(0f)] public float maxValue;
	    [MinValue(0f)] public float minValue;
	
	    [MinValue(0f)] public float startValue = 1f;
	
	    private BaseBouncingBehavior _chakramBullet;
	    private float _currentSize;
	    private bool _isActive = false;
	    protected override void OnActive()
	    {
	        _chakramBullet = _bullet.GetComponentInChildren<BaseBouncingBehavior>();
	        if (_chakramBullet == null)
	        {
	            DeActive();
	            return;
	        }

	        _isActive = true;
	
	        _currentSize = startValue;
	        UpdateSize(_currentSize);
	        _chakramBullet.OnReflect.AddListener(OnReflect);
	    }
	
	    private void OnReflect()
	    {
	        var amountIncrease = valueModified.GetValue(startValue);
	        if (IsValueReachLimit(_currentSize, amountIncrease, out _currentSize))
	        {
	            UpdateSize(_currentSize); //immediate set size and quit
	            _chakramBullet.OnReflect.RemoveListener(OnReflect);
	            // _bullet.transform.localScale = Vector3.one * currentSize; 
	        }
	        else
	        {
	            UpdateSize(_currentSize);
	        }
	    }
	
	    private bool IsValueReachLimit(float currentValue, float changeValue, out float valueShouldBe)
	    {
	        valueShouldBe = currentValue + changeValue;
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
	        _bullet.transform.localScale = new Vector3(
	            options.x == 0 ? _bullet.transform.localScale.x : (currentSize * options.x),
	            options.y == 0 ? _bullet.transform.localScale.y : (currentSize * options.y),
	            options.z == 0 ? _bullet.transform.localScale.z : (currentSize * options.z)
	        );
	    }
	
	
	    protected override void OnDeActive()
	    {
		    if(!_isActive) return;
		    _isActive = false;
		    _chakramBullet.OnReflect.RemoveListener(OnReflect);
	        _bullet.transform.localScale = Vector3.one;
	    }
	
	    public override IBulletBehavior Clone()
	    {
	        var clone = (ChakramBulletSizeBiggerOverTime)base.Clone();
	        clone.maxValue = maxValue;
	        clone.minValue = minValue;
	        clone.startValue = startValue;
	        clone.valueModified = valueModified.Clone();
	        clone.options = options;
	        return clone;
	    }
	}
}