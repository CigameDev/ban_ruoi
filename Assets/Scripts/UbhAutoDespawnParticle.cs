using System.Collections;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class UbhAutoDespawnParticle : UbhMonoBehaviour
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
			yield return new WaitForSeconds(0f);
			if (!pSystem.IsAlive(withChildren: true))
			{
				UnityEngine.Object.Destroy(base.gameObject);
				Manager.Instance.isEndGame = true;
				//UIManager.Instance.OnGameOver();
			}
		}
	}
}
