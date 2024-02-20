using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	/// <summary>
	/// interface register bullet behavior
	/// </summary>
	public interface IBulletBehavior
	{
	    bool IsAutoDestroy();
	    void Init(UbhBullet bullet);
	    void Active();
	    void DeActive();
	
	    void OnDestroy();
	
	    IBulletBehavior Clone();
	}
	
	[System.Serializable]
	public abstract class BaseBulletBehavior<T> : IBulletBehavior where T : BaseBulletBehavior<T>, new()
	{
	    protected UbhBullet _bullet;
	    public bool autoDestroy = true;
	
	    public bool IsAutoDestroy()
	    {
	        return autoDestroy;
	    }
	
	    public virtual void Init(UbhBullet bullet)
	    {
	        _bullet = bullet;
	    }
	
	    public void Active()
	    {
	        OnActive();
	    }
	
	    protected abstract void OnActive();
	
	    public void DeActive()
	    {
	        OnDeActive();
	    }
	
	    public virtual void OnDestroy()
	    {
	        //should clean if need when bullet get destroy
	    }
	
	    protected abstract void OnDeActive();
	
	    public virtual IBulletBehavior Clone()
	    {
	        var clone = new T();
	        clone.autoDestroy = autoDestroy;
	        return clone;
	    }
	}
}