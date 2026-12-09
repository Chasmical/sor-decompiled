using System;
using UnityEngine.Networking;

public class ExplodingBarrel : ObjectReal
{
	private PlayfieldObject savedDamagerObject;

	protected override void Awake()
	{
		base.Awake();
		this.shiftTowardWalls = true;
		base.Networkinteractable = false;
		base.NetworkdamageThreshold = 5;
		this.noDestroySound = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.dontDestroyImmediateOnClient = true;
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
			bool flag = false;
			if (this.savedDamagerObject != null && this.savedDamagerObject.playfieldObjectType == "Agent")
			{
				Agent agent = (Agent)this.savedDamagerObject;
				if (agent.isPlayer > 0 && !agent.localPlayer)
				{
					flag = true;
				}
			}
			this.gc.spawnerMain.SpawnExplosion(this.savedDamagerObject, this.tr.position, "Normal", false, -1, false, flag);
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
