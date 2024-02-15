using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	/// <summary>
	/// instance prefab inside bullet
	/// </summary>
	[System.Serializable]
	public class BulletBehaviorAttachSubPart : BaseBulletBehavior<BulletBehaviorAttachSubPart>
	{
	    public GameObject subPartPrefab;
	    private GameObject _instanceSubPart;
	    private IBulletSubPartCtrl _subPartCtrl;
	
	    public override void Init(UbhBullet bullet)
	    {
	        base.Init(bullet);
	        _instanceSubPart = subPartPrefab.Spawn(_bullet.transform);
	        _instanceSubPart.transform.localPosition = Vector3.zero;
	        _instanceSubPart.transform.localRotation = Quaternion.identity;
	        _subPartCtrl = _instanceSubPart.GetComponent<IBulletSubPartCtrl>();
	        _subPartCtrl?.Init(bullet);
	        bullet.OnSubBulletSpawn(_instanceSubPart); //load bullet stats to new part
	    }
	
	    protected override void OnActive()
	    {
	    }
	
	    protected override void OnDeActive()
	    {
	    }
	
	    public override void OnDestroy()
	    {
	        _instanceSubPart.Recycle();
	        _instanceSubPart = null;
	        _subPartCtrl = null;
	        base.OnDestroy();
	    }
	
	    public override IBulletBehavior Clone()
	    {
	        var clone = (BulletBehaviorAttachSubPart)base.Clone();
	        clone.subPartPrefab = subPartPrefab;
	        return clone;
	    }
	}
	
	
	public interface IBulletSubPartCtrl
	{
	    void Init(UbhBullet bullet);
	}
	
}