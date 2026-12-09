using System;
using UnityEngine;

public class DangerDetector : MonoBehaviour
{
	public Agent agent;

	private void Start()
	{
		this.agent = base.transform.parent.GetComponent<Agent>();
	}
}
