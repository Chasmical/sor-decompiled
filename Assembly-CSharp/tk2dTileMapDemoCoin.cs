using System;
using UnityEngine;

public class tk2dTileMapDemoCoin : MonoBehaviour
{
	public tk2dSpriteAnimator animator;

	private void Awake()
	{
		if (this.animator == null)
		{
			Debug.LogError("Coin - Assign animator in the inspector before proceeding.");
			base.enabled = false;
		}
		else
		{
			this.animator.enabled = false;
		}
	}

	private void OnBecameInvisible()
	{
		if (this.animator.enabled)
		{
			this.animator.enabled = false;
		}
	}

	private void OnBecameVisible()
	{
		if (!this.animator.enabled)
		{
			this.animator.enabled = true;
		}
	}
}
