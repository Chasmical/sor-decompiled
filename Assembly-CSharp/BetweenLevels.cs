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
		if (gameObject != null)
		{
			if (!gameObject.GetComponent<SessionDataBig>().multiplayerMode)
			{
				SceneManager.LoadScene("MainGame");
			}
			else
			{
				base.StartCoroutine(this.Testt());
			}
		}
		else
		{
			SceneManager.LoadScene("MainGame");
		}
	}

	private IEnumerator Testt()
	{
		if (GameObject.Find("NetworkManager").GetComponent<NetworkManagerExtra>().isServerTest)
		{
			GameObject.Find("NetworkManager").GetComponent<NetworkManagerExtra>().ServerChangeScene("MainGameTest");
		}
		yield return null;
		yield break;
	}

	private void Update()
	{
	}
}
