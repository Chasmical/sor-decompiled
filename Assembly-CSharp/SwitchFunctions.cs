using System;
using UnityEngine;

public class SwitchFunctions : MonoBehaviour
{
	private void Awake()
	{
		Debug.LogError("SWITCHFUNCTIONS AWAKE");
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}
}
