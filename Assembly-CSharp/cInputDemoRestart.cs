using System;
using UnityEngine;

public class cInputDemoRestart : MonoBehaviour
{
	public GUIText resetText;

	private void Start()
	{
		this.resetText.enabled = false;
	}

	private void OnMouseDown()
	{
		Application.LoadLevel(Application.loadedLevel);
	}
}
