using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	public interface IAbilitySubController
	{
		void Init(AbilityShooterRuntimeController abilityShooterRuntimeController);
		void DeActive();
		void Active();

		IAbilitySubController Clone();
	}
	
	[System.Serializable]
	public abstract class BaseAbilitySubController<T> : IAbilitySubController
		where T : BaseAbilitySubController<T>, new()
	{
		protected AbilityShooterRuntimeController _abilityShooterRuntime;

		public virtual void Init(AbilityShooterRuntimeController abilityShooterRuntimeController)
		{
			_abilityShooterRuntime = abilityShooterRuntimeController;
		}


		public void Active()
		{
			OnActive();
		}

		public void DeActive()
		{
			OnDeActive();
		}

		protected abstract void OnActive();
		protected abstract void OnDeActive();

		public virtual IAbilitySubController Clone()
		{
			var clone = new T();
			return clone;
		}
	}
}