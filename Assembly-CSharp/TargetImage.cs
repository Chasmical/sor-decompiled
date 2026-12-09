using System;
using UnityEngine;

public class TargetImage : MonoBehaviour
{
	public int alphaVal;

	public tk2dSprite spr;

	public Transform tr;

	public Agent agent;

	public MeshRenderer meshRenderer;

	private void Awake()
	{
		this.tr = base.transform;
		this.spr = this.tr.GetChild(0).GetComponent<tk2dSprite>();
		this.meshRenderer = this.spr.GetComponent<MeshRenderer>();
	}

	private void Start()
	{
	}
}
