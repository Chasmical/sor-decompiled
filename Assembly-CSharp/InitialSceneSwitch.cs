using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InitialSceneSwitch : MonoBehaviour
{
	private void Start()
	{
		SceneManager.LoadScene("MainGame");
	}
}
