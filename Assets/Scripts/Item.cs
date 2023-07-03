using DG.Tweening;
using UnityEngine;

public class Item : MonoBehaviour
{
	public int id;

	public LayerMask layerPlayer;

	public Sprite[] coin;

	private void OnEnable()
	{
		if (id == 0 || id == 4)
		{
			base.transform.DORotate(new Vector3(0f, 0f, 360f), 1f, RotateMode.FastBeyond360).SetEase(Ease.Linear).SetLoops(-1);
		}
	}

	private void OnDisable()
	{
		base.transform.DOKill();
	}

	private void FixedUpdate()
	{
		Collider2D collider2D = Physics2D.OverlapCircle(base.transform.position, 1f, layerPlayer);
		if (collider2D != null && collider2D.GetComponent<PlaneController>().isMagnetCountDown)
		{
			base.transform.position = Vector2.Lerp(base.transform.position, collider2D.transform.position, 10f / Vector3.Distance(base.transform.position, collider2D.transform.position) * Time.deltaTime);
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.tag.Equals("Player"))
		{
			switch (id)
			{
			case 0:
				PlaneController.Instance.AddCoin(10);
				break;
			case 1:
				PlaneController.Instance.AddHP();
				break;
			case 2:
				PlaneController.Instance.AddShield();
				PlaneController.Instance.isShieldCountDown = true;
				PlaneController.Instance.ShieldstartTime = Time.time;
				UIManager.Instance.ActiveCountDownShield(1f);
				break;
			case 3:
				PlaneController.Instance.AddUpLvItem();
				break;
			case 4:
				PlaneController.Instance.AddCoin(200);
				break;
			case 5:
				PlaneController.Instance.AddAimItem();
				PlaneController.Instance.isAimCountDown = true;
				PlaneController.Instance.AimstartTime = Time.time;
				UIManager.Instance.ActiveCountDownAim(1f);
				break;
			case 6:
				PlaneController.Instance.AddSpreadBulletItem();
				PlaneController.Instance.isDantoaCountDown = true;
				PlaneController.Instance.DantoastartTime = Time.time;
				UIManager.Instance.ActiveCountDownDantoa(1f);
				break;
			case 7:
				PlaneController.Instance.AddBoom();
				break;
			case 8:
				PlaneController.Instance.isLaserCountDown = true;
				PlaneController.Instance.LaserstartTime = Time.time;
				PlaneController.Instance.AddLaser();
				UIManager.Instance.ActiveCountDownLaser(1f);
				break;
			case 9:
				PlaneController.Instance.isMagnetCountDown = true;
				PlaneController.Instance.MagnetstartTime = Time.time;
				UIManager.Instance.ActiveCountDownMagnet(1f);
				break;
			}
			DestroyItem();
		}
	}

	public void DestroyItem()
	{
		base.gameObject.Recycle();
	}
}
