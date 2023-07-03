using UnityEngine;

public class DestroyEffect : MonoBehaviour
{
	public float TimeOff;

	private void OnEnable()
	{
		Invoke("Off", TimeOff);
	}

	public void Off()
	{
		base.gameObject.Recycle();
	}
}
