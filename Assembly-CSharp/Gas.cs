using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class Gas : PlayfieldObject
{
	public Agent agent;

	public int gasID;

	public int damage;

	public List<GameObject> objectList = new List<GameObject>();

	public TileInfo tileInfo;

	public float timeLeft;

	public List<string> contents = new List<string>();

	public List<Agent> agentsInGas = new List<Agent>();

	public GameObject particles;

	public InvItem syringe;

	public bool canCheck;

	public float timeUntilCheck;

	public ObjectReal sourceObject;

	[SyncVar]
	public bool destroying;

	public bool clientDestroyed;

	[SyncVar]
	public Vector3 gasParticlesPosition;

	[SyncVar]
	public string gasEffect;

	[SyncVar]
	public bool particlesFading;

	public bool neverGoAway;

	private void OnEnable()
	{
		if (!this.gc.serverPlayer)
		{
			this.DoEnable();
		}
	}

	public void DoEnable()
	{
		this.timeLeft = 10f;
		this.gc.gasesList.Add(this);
		this.agent = null;
		this.gasID = 0;
		this.damage = 0;
		this.objectList.Clear();
		this.contents.Clear();
		this.agentsInGas.Clear();
		this.syringe = null;
		this.canCheck = false;
		this.timeUntilCheck = 0.3f;
		this.Networkdestroying = false;
		this.clientDestroyed = false;
		this.NetworkparticlesFading = false;
		this.sourceObject = null;
		this.NetworkgasEffect = string.Empty;
		base.NetworkstartingChunk = 0;
		this.startingChunkReal = null;
		this.hasStartingChunkReal = false;
		this.neverGoAway = false;
		if (!this.gc.serverPlayer)
		{
			this.SetParticles();
		}
	}

	private void OnDisable()
	{
		this.gc.gasesList.Remove(this);
	}

	private void Start()
	{
		this.originalLocation = this.tr.position;
		this.curPosition = this.tr.position;
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		base.NetworkobjectName = "Gas";
		if (this.gc.multiplayerMode)
		{
			this.objectNetID = base.GetComponent<NetworkIdentity>().netId;
			if (!this.gc.serverPlayer)
			{
				this.contents.Add(this.gasEffect);
			}
		}
		this.playfieldObjectGas = this;
		this.isGas = true;
	}

	public void RecycleAwakeClient()
	{
		this.objectNetID = base.GetComponent<NetworkIdentity>().netId;
		this.contents.Add(this.gasEffect);
	}

	public void SetParticles()
	{
		GameObject gameObject = this.gc.spawnerMain.SpawnParticleEffect("Gas", this.gasParticlesPosition, 0f);
		gameObject.transform.parent = this.tr;
		gameObject.transform.localPosition = Vector3.zero;
		this.particles = gameObject;
		this.particles.GetComponent<ParticleSystem>().Play();
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.EnterRange(other.gameObject);
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		GameObject gameObject = other.gameObject;
		if (gameObject.CompareTag("Agent"))
		{
			Agent component = gameObject.GetComponent<Agent>();
			this.agentsInGas.Remove(component);
		}
	}

	public void EnterRange(GameObject myObject)
	{
		if (myObject.CompareTag("Agent") && !this.destroying)
		{
			Agent component = myObject.GetComponent<Agent>();
			if (!this.gc.loadComplete)
			{
				return;
			}
			if (this.gc.serverPlayer && component.isPlayer > 0 && !component.localPlayer)
			{
				return;
			}
			if (!this.gc.serverPlayer && !component.localPlayer)
			{
				return;
			}
			this.agentsInGas.Add(component);
			this.GasAgent(component);
		}
	}

	public void GasAgent(Agent myAgent)
	{
		if (!myAgent.statusEffects.hasTrait("ResistGas") && !myAgent.dead && !myAgent.ghost && !myAgent.objectAgent && !myAgent.hologram && !this.gc.cinematic)
		{
			foreach (string text in this.contents)
			{
				bool flag = false;
				foreach (StatusEffect statusEffect in myAgent.statusEffects.StatusEffectList)
				{
					if (statusEffect.statusEffectName == text)
					{
						flag = true;
					}
				}
				if (!flag && myAgent.movement.HasLOSPosition360(this.tr.position))
				{
					myAgent.statusEffects.AddStatusEffectSpecial(text, null, this.agent);
					if (this.syringe != null)
					{
						this.agent.statusEffects.IdentifySyringe(this.syringe.contents[0]);
					}
				}
			}
		}
	}

	public void UpdateGas()
	{
		if (this.gc.serverPlayer)
		{
			if (this.timeLeft > 0f)
			{
				if (!this.neverGoAway)
				{
					this.timeLeft -= Time.deltaTime;
				}
				if (this.timeLeft <= 0f)
				{
					this.StopGas();
				}
			}
		}
		else if (!this.clientDestroyed && this.particlesFading)
		{
			this.clientDestroyed = true;
			this.timeLeft = 0f;
			this.particles.GetComponent<ParticleSystem>().Stop();
			base.StartCoroutine(this.ParticlesFaded());
		}
	}

	public void StopGas()
	{
		if (this.particles != null)
		{
			this.particles.GetComponent<ParticleSystem>().Stop();
			base.StartCoroutine(this.ParticlesFaded());
		}
	}

	private IEnumerator ParticlesFaded()
	{
		this.NetworkparticlesFading = true;
		yield return new WaitForSeconds(1f);
		if (this.timeLeft <= 0f)
		{
			this.Networkdestroying = true;
			this.DestroyMe();
		}
		yield break;
	}

	public void LateUpdateGas()
	{
		Vector3 vector = new Vector3(this.tr.position.x, this.tr.position.y, -2f + this.tr.position.y * 100f / 100000f);
		this.tr.position = vector;
		this.canCheck = false;
		this.timeUntilCheck -= Time.deltaTime;
		if (this.timeUntilCheck <= 0f)
		{
			this.timeUntilCheck = 0.3f;
			this.canCheck = true;
			for (int i = 0; i < this.agentsInGas.Count; i++)
			{
				this.GasAgent(this.agentsInGas[i]);
			}
		}
	}

	private void UNetVersion()
	{
	}

	public bool Networkdestroying
	{
		get
		{
			return this.destroying;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.destroying, 2048U);
		}
	}

	public Vector3 NetworkgasParticlesPosition
	{
		get
		{
			return this.gasParticlesPosition;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.gasParticlesPosition, 4096U);
		}
	}

	public string NetworkgasEffect
	{
		get
		{
			return this.gasEffect;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.gasEffect, 8192U);
		}
	}

	public bool NetworkparticlesFading
	{
		get
		{
			return this.particlesFading;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.particlesFading, 16384U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.destroying);
			writer.Write(this.gasParticlesPosition);
			writer.Write(this.gasEffect);
			writer.Write(this.particlesFading);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 2048U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.destroying);
		}
		if ((base.syncVarDirtyBits & 4096U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.gasParticlesPosition);
		}
		if ((base.syncVarDirtyBits & 8192U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.gasEffect);
		}
		if ((base.syncVarDirtyBits & 16384U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.particlesFading);
		}
		if (!flag2)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
		if (initialState)
		{
			this.destroying = reader.ReadBoolean();
			this.gasParticlesPosition = reader.ReadVector3();
			this.gasEffect = reader.ReadString();
			this.particlesFading = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 2048) != 0)
		{
			this.destroying = reader.ReadBoolean();
		}
		if ((num & 4096) != 0)
		{
			this.gasParticlesPosition = reader.ReadVector3();
		}
		if ((num & 8192) != 0)
		{
			this.gasEffect = reader.ReadString();
		}
		if ((num & 16384) != 0)
		{
			this.particlesFading = reader.ReadBoolean();
		}
	}
}
