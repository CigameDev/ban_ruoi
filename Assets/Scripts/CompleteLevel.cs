using UnityEngine;

public class CompleteLevel : MonoBehaviour
{
	public void OnCompleteAnim()
	{
		base.gameObject.GetComponent<Animator>().SetBool("levelAnim", value: false);
		UIManager.Instance.levelText.gameObject.SetActive(value: false);
	}
}
