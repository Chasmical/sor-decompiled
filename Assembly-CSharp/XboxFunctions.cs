using System;
using UnityEngine;

public class XboxFunctions : MonoBehaviour
{
	private void Awake()
	{
		Debug.LogError("XBOXFUNCTIONS AWAKE");
		Object.DontDestroyOnLoad(base.gameObject);
	}
}
