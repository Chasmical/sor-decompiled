using System;
using UnityEngine.Networking;

public class SlimeBarrel : ObjectReal
{
	private PlayfieldObject savedDamagerObject;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		base.NetworkdamageThreshold = 5;
		base.Networkinteractable = false;
		this.pickUppable = true;
		this.customShadow = true;
		this.aimAtObject = true;
		this.attractAutoAim = true;
		this.dontAttractMelee = true;
		this.breakForAthleteQuest = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.savedDamagerObject = null;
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
		if (this.gc.levelTheme != 1 && this.gc.levelTheme != 2 && !this.gc.challenges.Contains("MixedUpLevels") && this.gc.serverPlayer)
		{
			base.NetworkobjectName = "SlimeBarrel";
			base.RemoveMe();
		}
		else if (this.wasSwitch)
		{
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		this.savedDamagerObject = damagerObject;
		if (this.gc.serverPlayer)
		{
			this.gc.spawnerMain.SpawnExplosion(damagerObject, this.tr.position, "Slime", false, -1, false, base.FindMustSpawnExplosionOnClients(damagerObject));
		}
		base.DestroyMe(damagerObject);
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
