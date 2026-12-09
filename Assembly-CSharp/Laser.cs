using System;
using System.Collections;
using Light2D;
using UnityEngine;
using UnityEngine.Networking;

public class Laser : ObjectReal
{
	public LaserEmitter laserEmitter;

	public LaserEmitter laserEmitter2;

	public Sprite lineLight;

	public bool clientFoundLaserEmitters;

	public bool tripLaserWaiting;

	public NetworkInstanceId laserEmitterID
	{
		get
		{
			return this.ora.networkInstanceId1;
		}
		set
		{
			this.ora.NetworknetworkInstanceId1 = value;
		}
	}

	public NetworkInstanceId laserEmitter2ID
	{
		get
		{
			return this.ora.networkInstanceId2;
		}
		set
		{
			this.ora.NetworknetworkInstanceId2 = value;
		}
	}

	public Color laserColor
	{
		get
		{
			return this.ora.color1;
		}
		set
		{
			this.ora.Networkcolor1 = value;
		}
	}

	public Vector3 laserScale
	{
		get
		{
			return this.ora.vector2_1;
		}
		set
		{
			this.ora.Networkvector2_1 = value;
		}
	}

	public void SetVars()
	{
		this.OnFloor = true;
		base.interactable = false;
		this.bulletsCanPass = true;
		this.mouseable = false;
		this.noInterest = true;
		base.noLight = true;
		this.noWreckage = true;
		base.damageAccumulates = false;
		base.fireProof = true;
		this.noDestroySound = true;
		this.collidersDontDisappear = true;
		this.ambientAudio = "LaserAmbience";
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.laserEmitter = null;
		this.laserEmitter2 = null;
		if (this.laserEmitterID != NetworkInstanceId.Invalid)
		{
			this.laserEmitterID = NetworkInstanceId.Invalid;
		}
		if (this.laserEmitter2ID != NetworkInstanceId.Invalid)
		{
			this.laserEmitter2ID = NetworkInstanceId.Invalid;
		}
		if (this.laserScale != Vector3.zero)
		{
			this.laserScale = Vector3.zero;
		}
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
				this.laserEmitterID = this.laserEmitter.GetComponent<NetworkIdentity>().netId;
				this.laserEmitter2ID = this.laserEmitter2.GetComponent<NetworkIdentity>().netId;
				this.laserEmitter.laserID = this.objectNetID;
				this.laserEmitter2.laserID = this.objectNetID;
			}
			else
			{
				base.StartCoroutine(this.FindLaserEmitters());
				this.SetColor();
				this.tr.localScale = new Vector3(this.laserScale.x, this.laserScale.y, 1f);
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
		Debug.LogError("LASER APPLY");
		int num;
		for (int i = 0; i < 5000; i = num + 1)
		{
			yield return new WaitForSeconds(1f);
			this.graphUpdateScene.Apply();
			Debug.LogError(string.Concat(new string[]
			{
				"LASER APPLY ",
				this.graphUpdateScene.modifyTag.ToString(),
				" - ",
				this.graphUpdateScene.setTag.ToString(),
				" - ",
				this.graphUpdateScene.tag
			}));
			num = i;
		}
		yield break;
	}

	private IEnumerator FindLaserEmitters()
	{
		do
		{
			GameObject gameObject = ClientScene.FindLocalObject(this.laserEmitterID);
			if (gameObject != null)
			{
				this.laserEmitter = gameObject.GetComponent<LaserEmitter>();
				this.laserEmitter.laser = this;
			}
			gameObject = ClientScene.FindLocalObject(this.laserEmitter2ID);
			if (gameObject != null)
			{
				this.laserEmitter2 = gameObject.GetComponent<LaserEmitter>();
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
		this.laserEmitter.securityType == "Noise";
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
		if (!this.destroying)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if (objectReal.objectName == "EventTriggerFloor" && objectReal.startingChunk == base.startingChunk)
				{
					((EventTriggerFloor)objectReal).functional = false;
				}
			}
			base.DestroyMe();
		}
	}

	public void TripLaser(Collider2D other)
	{
		if (other.CompareTag("Agent"))
		{
			base.StartCoroutine(this.TripLaserWait());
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
			if (!component.ghost && !component.objectAgent && !component.hologram && !component.statusEffects.hasTrait("IgnoreLasers") && !component.statusEffects.hasTrait("DontTriggerFloorHazards") && !component.shrunk)
			{
				this.laserEmitter.TripLaser(component, false);
				return;
			}
		}
		else if (other.CompareTag("Item"))
		{
			base.StartCoroutine(this.TripLaserWait());
			if (this.gc.multiplayerMode && !this.gc.serverPlayer)
			{
				return;
			}
			if (this.laserEmitter.securityType == "MetalDetector")
			{
				Item component2 = other.GetComponent<Item>();
				try
				{
					if (component2.invItem.IsRealWeapon(component2.owner))
					{
						this.laserEmitter.TripLaser(component2.owner, true);
					}
					goto IL_0160;
				}
				catch
				{
					goto IL_0160;
				}
			}
			this.laserEmitter.TripLaser(other.GetComponent<Item>().owner, true);
			IL_0160:
			if (this.gc.levelType == "Tutorial")
			{
				this.gc.tutorial.ThrowItemAtTarget();
				return;
			}
		}
		else if (other.CompareTag("MeleeHitbox"))
		{
			base.StartCoroutine(this.TripLaserWait());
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
			if (!agent.ghost && !agent.statusEffects.hasTrait("IgnoreLasers") && !agent.statusEffects.hasTrait("DontTriggerFloorHazards") && !agent.shrunk && agent.movement.HasLOSObject360(this))
			{
				this.laserEmitter.TripLaser(agent, false);
			}
		}
	}
}
