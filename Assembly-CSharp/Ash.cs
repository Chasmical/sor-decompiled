using System;

public class Ash : ObjectReal
{
	protected override void Awake()
	{
		base.Awake();
		base.interactable = false;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		base.noLight = true;
		base.damageAccumulates = false;
		base.fireProof = true;
		this.noShadow = true;
	}
}
