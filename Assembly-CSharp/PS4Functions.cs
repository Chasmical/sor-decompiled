using System;
using UnityEngine;

public class PS4Functions : MonoBehaviour
{
	private void Awake()
	{
		Debug.LogError("PS4FUNCTIONS AWAKE");
		Object.DontDestroyOnLoad(base.gameObject);
	}
}
