using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public interface IModifiedShotParam
	{
		public void DoModified(UbhBaseShot shot);
		public void UnDoModified(UbhBaseShot shot);

		public IModifiedShotParam Clone();
	}
	
	public abstract class BaseModifiedShotParam<T> : IModifiedShotParam where T : BaseModifiedShotParam<T>, new()
	{
		public abstract void DoModified(UbhBaseShot shot);

		public abstract void UnDoModified(UbhBaseShot shot);

		public virtual IModifiedShotParam Clone()
		{
			var clone = new T();
			return clone;
		}
	}

}