using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PermanentStarter : MonoBehaviour
{
	public static PermanentStarter permanentStarter;

	public MainGUI mainGUI;

	private void Awake()
	{
		Debug.LogError("PERMANENT STARTER");
		PermanentStarter.permanentStarter = this;
		SceneManager.SetActiveScene(SceneManager.GetSceneByName("MainGame"));
	}
}
