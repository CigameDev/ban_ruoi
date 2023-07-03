using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ManagerLoading : MonoBehaviour
{
	public Image loadingImg;
    //public Admobs admob;
	private void Start()
	{
		LoadLevel();
        ////admob = GameObject.Find("Admob").GetComponent<Admobs>();
        //Advertisements.Instance.Initialize();

		////admob.RequestInterstitial();

    }

	public void LoadLevel()
	{
		StartCoroutine(LoadAsyncGame());
	}

	private IEnumerator LoadAsyncGame()
	{
		AsyncOperation operation = SceneManager.LoadSceneAsync(1);
		operation.allowSceneActivation = false;
		while (!operation.isDone)
		{
			float progress = operation.progress;
			loadingImg.fillAmount = progress;
			if (progress == 0.9f)
			{
				loadingImg.fillAmount = 1f;
				operation.allowSceneActivation = true;
			}
			yield return null;
		}
	}
}
