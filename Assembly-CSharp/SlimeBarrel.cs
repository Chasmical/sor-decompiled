using System;
using UnityEngine.Networking;

public class SlimeBarrel : ObjectReal
{
	private PlayfieldObject savedDamagerObject;

	protected override void Awake()
	{
		base.Awake();
		this.shiftTowardWalls = true;
		base.NetworkdamageThreshold = 5;
		base.Networkinteractable = false;
		this.pickUppable = true;
		this.customShadow = true;
		this.aimAtObject = true;
		if (this.gc.levelTheme != 1 && this.gc.levelTheme != 2)
		{
			base.RemoveMe();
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
			bool flag = false;
			if (damagerObject != null && damagerObject.playfieldObjectType == "Agent")
			{
				Agent agent = (Agent)damagerObject;
				if (agent.isPlayer > 0 && !agent.localPlayer)
				{
					flag = true;
				}
			}
			this.gc.spawnerMain.SpawnExplosion(damagerObject, this.tr.position, "Slime", false, -1, false, flag);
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
