using System;
using UnityEngine;
using UnityEngine.UI;

public class Curtains : MonoBehaviour
{
	private GameController gc;

	public Image myImage;

	private void Awake()
	{
		base.GetComponent<Animator>().enabled = false;
	}

	public void StopAnim()
	{
		base.GetComponent<Animator>().enabled = false;
		base.GetComponent<Canvas>().enabled = false;
	}
}
