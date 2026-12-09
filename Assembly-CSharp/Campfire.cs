using System;
using UnityEngine.Networking;

public class Campfire : ObjectReal
{
	public Fire myFire;

	public int state
	{
		get
		{
			return this.ora.intList[0];
		}
		set
		{
			this.ora.intList[0] = value;
		}
	}

	public void SetVars()
	{
		this.OnFloor = true;
		base.interactable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		base.damageAccumulates = false;
		this.noInterest = true;
		base.noLight = true;
		base.fireProof = true;
		base.damageAccumulates = false;
		this.noShadow = true;
		base.SetSDangerousToWalk(true);
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.state = 0;
		this.myFire = null;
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
	}

	protected override void Start()
	{
		base.Start();
		this.myFire = this.gc.spawnerMain.SpawnFire(this, this.tr.position, false, true);
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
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
