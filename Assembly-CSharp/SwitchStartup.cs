using System;
using UnityEngine;

public class SwitchStartup : MonoBehaviour
{
	private GameController gc;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	public void InitializeSwitch()
	{
	}

	public void InitializeScene()
	{
	}

	public void SetInitialLanguage()
	{
		this.gc = GameController.gameController;
		string text = "english";
		this.gc.sessionDataBig.gameLanguage = text;
	}
}
