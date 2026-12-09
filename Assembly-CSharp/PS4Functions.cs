using System;
using UnityEngine;

public class PS4Functions : MonoBehaviour
{
	private void Awake()
	{
		Debug.LogError("PS4FUNCTIONS AWAKE");
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}
}
