using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BetweenLevels : MonoBehaviour
{
	private void Awake()
	{
		Debug.Log("In Between");
		GC.Collect();
		Resources.UnloadUnusedAssets();
		GameObject gameObject = GameObject.Find("SessionDataBig");
		if (!(gameObject != null))
		{
			SceneManager.LoadScene("MainGame");
			return;
		}
		if (!gameObject.GetComponent<SessionDataBig>().multiplayerMode)
		{
			SceneManager.LoadScene("MainGame");
			return;
		}
		base.StartCoroutine(this.Testt());
	}

	private IEnumerator Testt()
	{
		yield return null;
		yield break;
	}

	private void Update()
	{
	}
}
