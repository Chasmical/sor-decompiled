using System;
using UnityEngine.Networking;

public class ExplodingBarrel : ObjectReal
{
	private PlayfieldObject savedDamagerObject;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		base.Networkinteractable = false;
		base.NetworkdamageThreshold = 5;
		this.noDestroySound = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.dontDestroyImmediateOnClient = true;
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
		if (this.wasSwitch)
		{
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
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
		base.DestroyMe(damagerObject);
	}

	public override void DestroyMe3()
	{
		if (this.gc.serverPlayer)
		{
			this.gc.spawnerMain.SpawnExplosion(this.savedDamagerObject, this.tr.position, "Normal", false, -1, false, base.FindMustSpawnExplosionOnClients(this.savedDamagerObject));
		}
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
