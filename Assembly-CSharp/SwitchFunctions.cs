using System;
using UnityEngine;

public class SwitchFunctions : MonoBehaviour
{
	private void Awake()
	{
		Debug.LogError("SWITCHFUNCTIONS AWAKE");
		Object.DontDestroyOnLoad(base.gameObject);
	}
}
