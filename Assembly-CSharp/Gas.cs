using System;
using System.Collections;
using System.Collections.Generic;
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

	public bool clientDestroyed;

	public bool neverGoAway;

	public ObjectMultGas objectMultGas;

	public bool destroying
	{
		get
		{
			return this.objectMultGas.destroying;
		}
		set
		{
			this.objectMultGas.Networkdestroying = value;
		}
	}

	public Vector3 gasParticlesPosition
	{
		get
		{
			return this.objectMultGas.gasParticlesPosition;
		}
		set
		{
			this.objectMultGas.NetworkgasParticlesPosition = value;
		}
	}

	public string gasEffect
	{
		get
		{
			return this.objectMultGas.gasEffect;
		}
		set
		{
			this.objectMultGas.NetworkgasEffect = value;
		}
	}

	public bool particlesFading
	{
		get
		{
			return this.objectMultGas.destroying;
		}
		set
		{
			this.objectMultGas.Networkdestroying = value;
		}
	}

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
		this.isGas = true;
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
		this.destroying = false;
		this.clientDestroyed = false;
		this.particlesFading = false;
		this.sourceObject = null;
		this.gasEffect = string.Empty;
		base.startingChunk = 0;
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

	protected override void Awake()
	{
		base.Awake();
		this.objectMultGas = base.GetComponent<ObjectMultGas>();
	}

	private void Start()
	{
		this.originalLocation = this.tr.position;
		this.curPosition = this.tr.position;
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		base.objectName = "Gas";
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
		this.particles = this.tr.Find("P_Gas").gameObject;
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
		this.particlesFading = true;
		yield return new WaitForSeconds(1f);
		if (this.timeLeft <= 0f)
		{
			this.destroying = true;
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
