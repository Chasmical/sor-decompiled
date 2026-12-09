using System;
using UnityEngine.Networking;

public class CornerCombatHelper : ObjectReal
{
	protected override void Start()
	{
		base.Start();
		this.notRealObject = true;
		base.Networkinteractable = false;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.noInterest = true;
		base.NetworkobjectName = "CornerCombatHelper";
		this.objectRealID = this.gc.objectRealCount++;
		this.gc.objectRealDic.Add(this.objectRealID, this);
		this.gc.objectRealList.Add(this);
		this.tr.parent = this.gc.objectRealsNest.transform;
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
