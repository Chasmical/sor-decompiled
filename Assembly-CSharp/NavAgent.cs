using System;
using UnityEngine;
using UnityEngine.AI;

public class NavAgent : MonoBehaviour
{
	public Transform target;

	private NavMeshAgent agent;

	private void Start()
	{
		this.agent = base.GetComponent<NavMeshAgent>();
	}

	private void Update()
	{
		this.agent.SetDestination(this.target.position);
	}
}
