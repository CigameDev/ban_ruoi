using UnityEngine;

public class ExplosionBoss : MonoBehaviour
{
	public void DestroyParentObject()
	{
		base.gameObject.Recycle();
	}
}
