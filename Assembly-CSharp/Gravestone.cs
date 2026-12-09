using System;
using UnityEngine;
using UnityEngine.Networking;

public class Gravestone : ObjectReal
{
	public void SetVars()
	{
		base.NetworknoLight = true;
		base.Networkinteractable = false;
		base.NetworkdamageThreshold = 30;
		base.NetworkfireProof = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.breakForAthleteQuest = true;
		this.chestMoneyTier = 12;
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
		if ((!this.destroyed && !this.destroying) || this.objectBeingThrown)
		{
			this.gc.sessionData.gravestonesDestroyed++;
			if (this.gc.sessionData.gravestonesDestroyed >= this.gc.unlocks.gravestoneUnlockAmount)
			{
				this.gc.unlocks.DoUnlock("Vampire", "Agent");
			}
			if (this.gc.serverPlayer)
			{
				int num = 20;
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
				if (this.lastHitByAgent != null)
				{
					num = this.lastHitByAgent.DetermineLuck(num, "DestroyGravestone", true);
				}
				if (this.gc.percentChance(num))
				{
					Agent agent = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(this.tr.position, null, 0.96f, 1.28f, true, true), this, "Ghost", "Gravestone", this.lastHitByAgent);
				}
			}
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
