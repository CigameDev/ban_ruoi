using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{

	/// <summary>
	/// interface for tracking position consecutive
	/// </summary>
	public interface ISupplyPosition
	{
		Vector3 GetPosition();

		bool IsHasValidPosition();
		public void RegisterOnStopSupply(UnityAction onStopSupply);
		public void UnRegisterOnStopSupply(UnityAction onStopSupply);
		bool RefreshSupply();
	}

	public interface IChangeSupplyPosition : ISupplyPosition
	{
		public void RegisterOnChangeSupply(UnityAction onChangeSupply);
		public void UnRegisterOnChangeSupply(UnityAction onChangeSupply);
	}

	public interface IArea
	{
		Vector3 GetRadius();
		Vector3 GetCenter();
		Collider2D GetCollider();
	}
}