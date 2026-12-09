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
		if (!GameObject.Find("SessionDataBig").GetComponent<SessionDataBig>().multiplayerMode)
		{
			SceneManager.LoadSceneAsync("MainGame");
		}
		else
		{
			base.StartCoroutine(this.Testt());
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
