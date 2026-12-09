using System;
using UnityEngine;

public class LightObject : ObjectReal
{
	private GameObject astar;

	public string lightColor;

	public int lightSize;

	public int lightSizeMedX;

	public int lightSizeMedY;

	public void SetVars()
	{
		this.notRealObject = true;
		base.interactable = false;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.noInterest = true;
		this.noShadow = true;
		this.simpleObject = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
		this.lightColor = string.Empty;
		this.lightSize = 0;
		this.lightSizeMedX = 0;
		this.lightSizeMedY = 0;
	}

	protected override void Start()
	{
		base.Start();
	}
}
