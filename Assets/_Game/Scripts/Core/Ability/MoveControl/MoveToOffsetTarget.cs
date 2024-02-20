using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SpaceShip.Core
{
	
	[System.Serializable]
	public class MoveToOffsetTarget : BaseMoveCtrl<MoveToOffsetTarget>
	{
		public Vector3 offsetTarget;
		private Coroutine _coroutineKeepPos;
		private MonoBehaviour _monoBehaviour;

		public override void DoMove(Vector3 target, GameObject gameObject, MonoBehaviour monoBehaviour)
		{
			_monoBehaviour = monoBehaviour;
			_coroutineKeepPos = monoBehaviour.StartCoroutine(KeepPosition(target, gameObject));
		}

		public override void DoMove(ISupplyPosition target, GameObject gameObject, MonoBehaviour monoBehaviour)
		{
			DoMove(target.GetPosition(), gameObject, monoBehaviour);
		}

		public override void OnDisable()
		{
			if (_monoBehaviour != null)
			{
				_monoBehaviour.StopCoroutine(_coroutineKeepPos);
			}
		}

		public IEnumerator KeepPosition(Vector3 target, GameObject targetCtrl)
		{
			var wait = new WaitForEndOfFrame();
			while (true)
			{
				targetCtrl.transform.position = target + offsetTarget;
				yield return wait;
			}
		}

		public override IMoveCtrl Clone()
		{
			var clone = (MoveToOffsetTarget)base.Clone();
			clone.offsetTarget = offsetTarget;
			return clone;
		}
	}
	
}