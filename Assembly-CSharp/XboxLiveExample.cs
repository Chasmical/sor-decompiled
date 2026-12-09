using System;
using UnityEngine;

public class XboxLiveExample : MonoBehaviour
{
	private string debugText = string.Empty;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
		GUI.Label(new Rect(10f, 10f, 300f, 50f), this.debugText);
	}
}
