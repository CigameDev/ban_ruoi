using System.Collections;
using UnityEngine;

public class ExplosionBullet : MonoBehaviour
{
	private float startTime;

	private bool isCountDown;

	private void OnEnable()
	{
		StartCoroutine(CheckIfAliveCoroutine());
	}

	private IEnumerator CheckIfAliveCoroutine()
	{
		ParticleSystem pSystem = GetComponent<ParticleSystem>();
		while (true)
		{
			yield return new WaitForSeconds(0.1f);
			if (!pSystem.IsAlive(withChildren: true))
			{
				base.gameObject.Recycle();
			}
		}
	}
}
