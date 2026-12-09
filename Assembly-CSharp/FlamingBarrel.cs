using System;
using UnityEngine;

public class FlamingBarrel : ObjectReal
{
	private PlayfieldObject savedDamagerObject;

	public void SetVars()
	{
		base.damageThreshold = 5;
		base.interactable = false;
		base.noLight = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.canStartFireInObject = true;
		this.ambientAudio = "FlamingBarrelCrackle";
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		try
		{
			GameObject gameObject = this.tr.Find("LightTemp2(Clone)").gameObject;
			gameObject.Recycle();
			gameObject.transform.position = new Vector2(-100f, -100f);
		}
		catch
		{
		}
		this.savedDamagerObject = null;
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || !this.ora.hasParticleEffect)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = this.ora.hasParticleEffect;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.ora.hasParticleEffect = worldData.boolList[elementPosition];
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
		if (!this.gc.serverPlayer && !this.ora.hasParticleEffect && this.gc.levelType != "HomeBase")
		{
			this.gc.audioHandler.Stop(this, "FlamingBarrelCrackle");
			return;
		}
		this.CreateFireParticles();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (!(myAction == "StartFireInObject"))
			{
				if (!(myAction == "StopFireInObject"))
				{
					if (!(myAction == "CreateFireParticles"))
					{
						if (myAction == "StopFireParticles")
						{
							if (!this.gc.serverPlayer)
							{
								this.StopFireParticles();
							}
						}
					}
					else if (!this.gc.serverPlayer)
					{
						this.CreateFireParticles();
					}
				}
				else
				{
					this.StopFireInObject(null);
				}
			}
			else
			{
				this.StartFireInObject();
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void StartFireInObject()
	{
		base.StartFireInObject();
		if (this.gc.serverPlayer)
		{
			if (!this.ora.hasParticleEffect)
			{
				this.CreateFireParticles();
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "CreateFireParticles");
				return;
			}
		}
		else
		{
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "StartFireInObject");
		}
	}

	public void CreateFireParticles()
	{
		this.gc.spawnerMain.SpawnLightTemp(this.tr.position, this, "Fire");
		Vector3 vector = new Vector3(this.tr.position.x, this.tr.position.y + 0.24f, this.tr.position.z);
		if (this.attachedParticleEffect == null)
		{
			this.attachedParticleEffect = this.gc.spawnerMain.SpawnParticleEffect("FireBarrel", vector, 0f).GetComponent<ParticleEffect>();
		}
		else
		{
			this.attachedParticleEffect.tr.position = vector;
		}
		this.attachedParticleEffect.transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
		this.myParticleSystem = this.attachedParticleEffect.GetComponent<ParticleSystem>();
		this.myParticleSystem.emission.enabled = true;
		base.StartCoroutine(base.WaitToStartAmbientAudio());
		this.ora.hasParticleEffect = true;
	}

	public override void StopFireInObject(Agent myAgent)
	{
		base.StopFireInObject(myAgent);
		if (this.ora.hasParticleEffect)
		{
			if (this.gc.serverPlayer)
			{
				this.StopFireParticles();
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "StopFireParticles");
			}
			else
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "StopFireInObject");
			}
			if (myAgent != null && myAgent.localPlayer)
			{
				this.gc.sessionData.firesExtinguished[myAgent.isPlayer]++;
				if (this.gc.sessionData.firesExtinguished[myAgent.isPlayer] == this.gc.unlocks.fireUnlockAmount)
				{
					this.gc.unlocks.DoUnlock("Firefighter", "Agent");
				}
			}
		}
	}

	public override void StopFireParticles()
	{
		base.StopFireParticles();
		this.gc.audioHandler.Stop(this, "FlamingBarrelCrackle");
		if (this.lightTemp != null)
		{
			this.lightTemp.RecycleMe();
		}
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
			this.savedDamagerObject = damagerObject;
			base.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe3()
	{
		if ((this.gc.serverPlayer || !this.objectBeingThrown) && this.attachedParticleEffect != null && this.ora.hasParticleEffect)
		{
			this.gc.spawnerMain.SpawnFire(this.tossedBy, this.tr.position);
		}
	}
}
