using System;
using UnityEngine;

public class Gravestone : ObjectReal
{
	public void SetVars()
	{
		base.noLight = true;
		base.interactable = false;
		base.damageThreshold = 30;
		base.fireProof = true;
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
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (!this.destroying)
		{
			if ((!base.destroyed && !this.destroying) || this.objectBeingThrown)
			{
				this.gc.sessionData.gravestonesDestroyed++;
				if (this.gc.sessionData.gravestonesDestroyed >= this.gc.unlocks.gravestoneUnlockAmount)
				{
					this.gc.unlocks.DoUnlock("Vampire", "Agent");
				}
				if (this.gc.serverPlayer)
				{
					int num = 20;
					if (this.gc.streamingWorld)
					{
						global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
					}
					else
					{
						global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
					}
					if (this.lastHitByAgent != null)
					{
						num = this.lastHitByAgent.DetermineLuck(num, "DestroyGravestone", true);
					}
					if (this.gc.percentChance(num))
					{
						Agent agent = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(this.tr.position, null, 0.96f, 1.28f, true, true), this, "Ghost", "Gravestone", this.lastHitByAgent);
						if (this.gc.percentChance(66))
						{
							agent.inventory.FillAgent();
						}
					}
				}
			}
			base.DestroyMe(damagerObject);
		}
	}
}
