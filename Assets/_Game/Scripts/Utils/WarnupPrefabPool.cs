using System;
using System.Collections;
using System.Collections.Generic;
using BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform;
using DG.Tweening;
using UnityEngine;

namespace SpaceShip.Utils
{
	
	public class WarnupPrefabPool : MonoBehaviour
	{
		public float timeRecycle = 10f;
		private void Awake()
		{
			
		}

		private void OnDisable()
		{
			Debug.Log("Thunder Disabled");
		}

		private void OnEnable()
		{
			Warmup();
		}

		private void Warmup()
		{
			var thisBehavior = this;
			var sequence = DOTween.Sequence();
			transform.GetChild(0).gameObject.SetActive(true);
			sequence.AppendInterval(timeRecycle).AppendCallback(() =>
			{
				transform.GetChild(0).gameObject.SetActive(false);
				thisBehavior.enabled = false;
				thisBehavior.gameObject.SetActive(false);
				thisBehavior.transform.localPosition = Vector3.zero;
			});
		}
	}
	
}