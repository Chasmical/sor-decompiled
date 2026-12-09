using System;
using UnityEngine;

public class AnimatedLogo : MonoBehaviour
{
	private GameController gc;

	public Sprite logoChinese;

	private void Start()
	{
		this.gc = GameController.gameController;
	}

	public void FinishedAnimating()
	{
		this.gc.tutorial.LogoFinished();
	}

	private void Update()
	{
	}
}
