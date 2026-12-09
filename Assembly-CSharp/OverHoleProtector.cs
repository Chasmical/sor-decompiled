using System;
using UnityEngine;

public class OverHoleProtector : MonoBehaviour
{
	private GameController gc;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.EnterRange(other.gameObject);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		this.EnterRange(other.gameObject);
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		this.ExitRange(other.gameObject);
	}

	public void EnterRange(GameObject myObject)
	{
		if (this.gc.loadComplete && myObject.CompareTag("Agent"))
		{
			Agent component = myObject.GetComponent<Agent>();
			component.SetOverHole(true);
		}
	}

	public void ExitRange(GameObject myObject)
	{
		if (myObject.CompareTag("Agent"))
		{
			Agent component = myObject.GetComponent<Agent>();
			if (!component.FellInHole())
			{
				component.SetOverHole(false);
			}
		}
	}
}
