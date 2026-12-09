using System;
using UnityEngine;

public class Target : MonoBehaviour
{
	public Transform tr;

	public Movement movement;

	public float curTargetDistance;

	public float curTargetDistanceItem;

	public float targetOffset;

	public float magnitude;

	public PlayfieldObject playfieldObject;

	public string targetType;

	private void Awake()
	{
		this.tr = base.transform;
		this.movement = base.GetComponent<Movement>();
	}

	private void Start()
	{
	}

	public bool AttackTowardTarget()
	{
		return this.magnitude > 0f;
	}
}
