using System;
using UnityEngine;
using UnityEngine.UI;

public class TestScript : MonoBehaviour
{
	private void Start()
	{
		base.GetComponent<Button>().Select();
		Debug.Log(base.GetComponent<Button>().spriteState.highlightedSprite);
	}

	private void Update()
	{
	}
}
