using System;
using UnityEngine.Networking;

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

	private void UNetVersion()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2;
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
	}
}
