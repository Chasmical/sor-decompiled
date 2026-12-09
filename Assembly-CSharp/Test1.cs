using System;
using System.Collections;
using UnityEngine;

public class Test1 : MonoBehaviour
{
	private GameController gc;

	private void Start()
	{
		this.gc = GameController.gameController;
	}

	private IEnumerator TestC()
	{
		while (this.gc.playerAgent == null)
		{
			yield return null;
		}
		for (;;)
		{
			for (int i = 0; i < 10000; i++)
			{
				if (!this.gc.playerAgent.oma.frozen)
				{
				}
			}
			yield return null;
		}
		yield break;
	}

	private void Update()
	{
		for (int i = 0; i < 10000; i++)
		{
			if (!this.gc.playerAgent.frozen)
			{
			}
		}
	}
}
