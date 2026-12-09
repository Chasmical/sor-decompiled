using System;
using System.Collections;
using System.Runtime.InteropServices;
using Light2D;
using UnityEngine;
using UnityEngine.Networking;

public class Laser : ObjectReal
{
	public LaserEmitter laserEmitter;

	public LaserEmitter laserEmitter2;

	public Sprite lineLight;

	[SyncVar]
	public NetworkInstanceId laserEmitterID;

	[SyncVar]
	public NetworkInstanceId laserEmitter2ID;

	[SyncVar]
	public Color laserColor;

	[SyncVar]
	public Vector3 laserScale;

	public bool clientFoundLaserEmitters;

	public bool tripLaserWaiting;

	public void SetVars()
	{
		this.OnFloor = true;
		base.Networkinteractable = false;
		this.bulletsCanPass = true;
		this.mouseable = false;
		this.noInterest = true;
		base.NetworknoLight = true;
		this.noWreckage = true;
		base.NetworkdamageAccumulates = false;
		base.NetworkfireProof = true;
		this.noDestroySound = true;
		this.collidersDontDisappear = true;
		this.ambientAudio = "LaserAmbience";
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.laserEmitter = null;
		this.laserEmitter2 = null;
		this.NetworklaserEmitterID = NetworkInstanceId.Invalid;
		this.NetworklaserEmitter2ID = NetworkInstanceId.Invalid;
		this.NetworklaserScale = Vector3.zero;
		this.clientFoundLaserEmitters = false;
		this.tripLaserWaiting = false;
		base.StopAllCoroutines();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.lightSprite = base.GetComponentInChildren<LightSprite>();
		this.lightSprite.Sprite = this.lineLight;
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.NetworklaserEmitterID = this.laserEmitter.GetComponent<NetworkIdentity>().netId;
				this.NetworklaserEmitter2ID = this.laserEmitter2.GetComponent<NetworkIdentity>().netId;
				this.laserEmitter.NetworklaserID = this.objectNetID;
				this.laserEmitter2.NetworklaserID = this.objectNetID;
			}
			else
			{
				base.StartCoroutine(this.FindLaserEmitters());
				this.SetColor();
				this.tr.localScale = this.laserScale;
				base.StartCoroutine(this.SetLaserLightDirectionScale());
			}
		}
		this.spr.GetComponent<Renderer>().sharedMaterial = this.gc.spawnerMain.normalObjectShaderMaterial;
		this.defaultShader = this.gc.normalShader;
		base.StartCoroutine(this.SetSizeAndShape());
		base.StartCoroutine(this.WaitForActive());
		base.SetTileOwner();
		base.StartCoroutine(base.WaitToStartAmbientAudio());
	}

	public IEnumerator WaitForActive()
	{
		while (!this.activeObject)
		{
			yield return new WaitForSeconds(1f);
		}
		this.graphUpdateScene.Apply();
		yield break;
	}

	private IEnumerator FindLaserEmitters()
	{
		do
		{
			GameObject myGo = null;
			myGo = null;
			myGo = ClientScene.FindLocalObject(this.laserEmitterID);
			if (myGo != null)
			{
				this.laserEmitter = myGo.GetComponent<LaserEmitter>();
				this.laserEmitter.laser = this;
			}
			myGo = null;
			myGo = ClientScene.FindLocalObject(this.laserEmitter2ID);
			if (myGo != null)
			{
				this.laserEmitter2 = myGo.GetComponent<LaserEmitter>();
				this.laserEmitter2.laser = this;
			}
			yield return new WaitForSeconds(0.1f);
		}
		while (this.laserEmitter == null || this.laserEmitter2 == null);
		this.clientFoundLaserEmitters = true;
		yield break;
	}

	private IEnumerator SetSizeAndShape()
	{
		while (this.laserEmitter == null)
		{
			yield return null;
		}
		if (!this.gc.serverPlayer)
		{
			while (!this.clientFoundLaserEmitters)
			{
				yield return null;
			}
		}
		if (this.laserEmitter.direction == "N" || this.laserEmitter.direction == "S")
		{
			this.objectHitbox.transform.eulerAngles = new Vector3(this.objectHitbox.transform.eulerAngles.x, this.objectHitbox.transform.eulerAngles.y, 90f);
			this.objectCollider.size = new Vector2(0.16f, 1f);
			this.objectCollider.offset = new Vector2(0f, 0f);
			this.objectHitbox.size = new Vector2(1f, 0.16f);
			this.objectHitbox.offset = new Vector2(0f, 0f);
		}
		else
		{
			this.objectHitbox.transform.eulerAngles = new Vector3(this.objectHitbox.transform.eulerAngles.x, this.objectHitbox.transform.eulerAngles.y, 0f);
			this.objectCollider.size = new Vector2(1f, 0.16f);
			this.objectCollider.offset = new Vector2(0f, 0f);
			this.objectHitbox.size = new Vector2(1f, 0.16f);
			this.objectHitbox.offset = new Vector2(0f, 0f);
		}
		if (this.laserEmitter.securityType == "Noise")
		{
		}
		yield break;
	}

	private IEnumerator SetLaserLightDirectionScale()
	{
		while (this.laserEmitter == null)
		{
			yield return null;
		}
		if (!this.gc.serverPlayer)
		{
			while (!this.clientFoundLaserEmitters)
			{
				yield return null;
			}
		}
		if (this.laserEmitter.direction == "N" || this.laserEmitter.direction == "S")
		{
			this.lightSprite.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
			this.lightSprite.transform.localScale = new Vector3(1f, 0.4f, 1f);
		}
		else
		{
			this.lightSprite.transform.localEulerAngles = Vector3.zero;
			this.lightSprite.transform.localScale = new Vector3(1f, 0.4f, 1f);
		}
		yield break;
	}

	public void SetColor()
	{
		this.spr.color = this.laserColor;
		this.lightSprite.Color = this.laserColor;
		this.lightSprite.mustForceUpdate = true;
		this.lightSprite.gameObject.SetActive(true);
		Color color = this.spr.color;
		color.a = 0.6f;
		this.spr.color = color;
		this.defaultColor = this.spr.color;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (!this.tripLaserWaiting)
		{
			base.StartCoroutine(this.TripLaserWait());
			this.TripLaser(other);
		}
	}

	private IEnumerator TripLaserWait()
	{
		this.tripLaserWaiting = true;
		yield return new WaitForSeconds(0.1f);
		this.tripLaserWaiting = false;
		yield break;
	}

	public override void DestroyMe()
	{
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealList[i];
			if (objectReal.objectName == "EventTriggerFloor" && objectReal.startingChunk == this.startingChunk)
			{
				EventTriggerFloor eventTriggerFloor = (EventTriggerFloor)objectReal;
				eventTriggerFloor.Networkfunctional = false;
			}
		}
		base.DestroyMe();
	}

	public void TripLaser(Collider2D other)
	{
		if (other.CompareTag("Agent"))
		{
			Agent component = other.GetComponent<Agent>();
			if (this.gc.multiplayerMode)
			{
				if (this.gc.serverPlayer && component.isPlayer != 0 && !component.localPlayer)
				{
					return;
				}
				if (!this.gc.serverPlayer && !component.localPlayer)
				{
					return;
				}
			}
			if (!component.ghost && !component.objectAgent && !component.hologram && !component.statusEffects.hasTrait("IgnoreLasers"))
			{
				this.laserEmitter.TripLaser(component, false);
			}
		}
		else if (other.CompareTag("Item"))
		{
			if (this.gc.multiplayerMode && !this.gc.serverPlayer)
			{
				return;
			}
			this.laserEmitter.TripLaser(other.GetComponent<Item>().owner, true);
			if (this.gc.levelType == "Tutorial")
			{
				this.gc.tutorial.ThrowItemAtTarget();
			}
		}
		else if (other.CompareTag("MeleeHitbox"))
		{
			Agent agent = other.GetComponent<MeleeColliderBox>().meleeHitbox.myMelee.agent;
			if (this.gc.multiplayerMode)
			{
				if (this.gc.serverPlayer && agent.isPlayer != 0 && !agent.localPlayer)
				{
					return;
				}
				if (!this.gc.serverPlayer && !agent.localPlayer)
				{
					return;
				}
			}
			if (!agent.ghost && !agent.statusEffects.hasTrait("IgnoreLasers") && agent.movement.HasLOSObjectNormal(this))
			{
				this.laserEmitter.TripLaser(agent, false);
			}
		}
	}

	private void UNetVersion()
	{
	}

	public NetworkInstanceId NetworklaserEmitterID
	{
		get
		{
			return this.laserEmitterID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.laserEmitterID, 1048576U);
		}
	}

	public NetworkInstanceId NetworklaserEmitter2ID
	{
		get
		{
			return this.laserEmitter2ID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.laserEmitter2ID, 2097152U);
		}
	}

	public Color NetworklaserColor
	{
		get
		{
			return this.laserColor;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Color>(value, ref this.laserColor, 4194304U);
		}
	}

	public Vector3 NetworklaserScale
	{
		get
		{
			return this.laserScale;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.laserScale, 8388608U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.laserEmitterID);
			writer.Write(this.laserEmitter2ID);
			writer.Write(this.laserColor);
			writer.Write(this.laserScale);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.laserEmitterID);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.laserEmitter2ID);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.laserColor);
		}
		if ((base.syncVarDirtyBits & 8388608U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.laserScale);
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
			this.laserEmitterID = reader.ReadNetworkId();
			this.laserEmitter2ID = reader.ReadNetworkId();
			this.laserColor = reader.ReadColor();
			this.laserScale = reader.ReadVector3();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.laserEmitterID = reader.ReadNetworkId();
		}
		if ((num & 2097152) != 0)
		{
			this.laserEmitter2ID = reader.ReadNetworkId();
		}
		if ((num & 4194304) != 0)
		{
			this.laserColor = reader.ReadColor();
		}
		if ((num & 8388608) != 0)
		{
			this.laserScale = reader.ReadVector3();
		}
	}
}
