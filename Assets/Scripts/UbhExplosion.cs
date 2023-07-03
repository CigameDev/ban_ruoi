public class UbhExplosion : UbhMonoBehaviour
{
	private void OnAnimationFinish()
	{
		base.gameObject.Recycle();
	}
}
