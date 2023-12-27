using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

namespace SpaceShip.Core
{
	
	public class BulletControllerTarget : BulletController,IReceiveTarget
	{
		private Vector3 target;
		private UbhBullet ubhBullet;
		private bool isArrived;
		public UnityEvent eventOnArrived;
		public float speed;

		public UbhBullet Bullet
		{
			get
			{
				if (ubhBullet == null)
				{
					ubhBullet.GetComponent<UbhBullet>();
				}

				return ubhBullet;
			}
		}
		protected virtual void OnDisable()
		{
			StopAllCoroutines();
		}
		
		public void SetTarget(Vector3 memoryPos)
		{
			isArrived = false;
			target = memoryPos;
			transform.DOMove(target, speed);
		}


		private void OnArrived()
		{
			Debug.Log($"OnArrived {GetInstanceID()} ");
			StopAllCoroutines();
			GetComponent<Rigidbody2D>().velocity = Vector2.zero;
			eventOnArrived?.Invoke();	
		}
	}
	
}