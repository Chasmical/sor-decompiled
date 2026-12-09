using System;
using System.Collections;
using UnityEngine;

public class Bullet : PlayfieldObject
{
	public Agent agent;

	public Agent explosionOwner;

	public ObjectReal objectReal;

	public Item item;

	public Collider2D cameFromCollider;

	public int bulletID;

	public int bulletNetID;

	public int belongsToUID;

	public int damage;

	public int damageMod;

	public int speed;

	public float timeSinceLaunch;

	public float timeToDamage;

	public float timeToSendAimPoint;

	public string cameFromWeapon;

	public InvItem gun;

	public float myParticleScale;

	public bool doingFakeHit;

	public bool fakeDestroyed;

	public bool playedBulletHitEffect;

	public bool mustExplode;

	public bool explosionFromNonLocalPlayer;

	public bool silenced;

	public bool rubber;

	public bool destroying;

	public bool needsOnTriggerStay;

	public int moreAccuracy;

	public bool didSetParticleStoppingPoint;

	public bool streamBullet;

	public bool alteredSpeed;

	public int bulletsSpent;

	private bool exploding;

	private string substance;

	public GameObject particles;

	public bool fireParticlesStopped;

	public string statusEffect;

	public Vector3 particleStoppingPoint;

	public Transform dirHelper;

	public Movement movement;

	public TileInfo tileInfo;

	public BulletHitbox bulletHitboxScript;

	public BulletCollider bulletCollider;

	public BoxCollider2D bulletHitbox;

	public CircleCollider2D bulletHitboxColliderReal;

	public CircleCollider2D bulletColliderReal;

	public tk2dSprite bulletSprite;

	private MeshRenderer meshRenderer;

	private Transform bulletSpriteTr;

	private RaycastHit2D[] hitsAlloc;

	private int normalBulletSpriteID;

	private int revolverBulletSpriteID;

	private int clearBulletSpriteID;

	private int tranquilizerSpriteID;

	private int rocketSpriteID;

	private int taserBulletID;

	private int shrinkerID;

	private int freezeRayID;

	private int laserID;

	private int zombieSpitID;

	private int mindControlID;

	private bool awoken;

	private bool doTempAwake;

	public LayerMask myLayerMask;

	public float stoppingPointDistance;

	public PlayfieldObject stoppingPointObject;

	private Coroutine floorCheckCoroutine;

	public bool bulletFireStopped;

	protected override void Awake()
	{
		if (!this.awoken)
		{
			this.RealAwake();
		}
	}

	public void RealAwake()
	{
		if (this.awoken)
		{
			return;
		}
		base.Awake();
		this.awoken = true;
		this.movement = base.GetComponent<Movement>();
		this.hitsAlloc = new RaycastHit2D[20];
		this.dirHelper = this.tr.Find("DirHelper").transform;
		base.objectName = "Bullet";
		this.playfieldObjectType = "Bullet";
		this.playfieldObjectBullet = this;
		this.isBullet = true;
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		this.bulletSprite = base.transform.GetChild(0).transform.GetChild(0).GetComponent<tk2dSprite>();
		this.bulletSpriteTr = this.bulletSprite.transform;
		this.meshRenderer = this.bulletSprite.GetComponent<MeshRenderer>();
		this.bulletHitboxScript = base.transform.GetChild(0).GetComponent<BulletHitbox>();
		this.bulletCollider = this.tr.Find("BulletCollider").GetComponent<BulletCollider>();
		this.bulletHitboxColliderReal = this.bulletHitboxScript.GetComponent<CircleCollider2D>();
		if (this.bulletCollider != null)
		{
			this.bulletColliderReal = this.bulletCollider.GetComponent<CircleCollider2D>();
		}
		if (this.gc.scaledDown)
		{
			base.transform.localScale = new Vector3(0.66f, 0.66f, 1f);
		}
		if (this.gc.activePooling)
		{
			if (this.bulletHitboxColliderReal != null)
			{
				this.bulletHitboxColliderReal.enabled = false;
			}
			if (this.bulletCollider != null)
			{
				this.bulletColliderReal.enabled = false;
			}
		}
		if (this.gc.lightingType != "Full" && this.gc.loadComplete && base.name.Contains("Fire"))
		{
			this.tr.Find("LightTemp2").gameObject.SetActive(false);
		}
		if (this.tr.Find("LightTemp2"))
		{
			this.lightTemp = this.tr.Find("LightTemp2").GetComponent<LightTemp>();
		}
		this.TempAwake();
		this.normalBulletSpriteID = this.bulletSprite.GetSpriteIdByName("Bullet");
		this.revolverBulletSpriteID = this.bulletSprite.GetSpriteIdByName("RevolverBullet");
		this.clearBulletSpriteID = this.bulletSprite.GetSpriteIdByName("Clear");
		this.tranquilizerSpriteID = this.bulletSprite.GetSpriteIdByName("TranquilizerDart");
		this.rocketSpriteID = this.bulletSprite.GetSpriteIdByName("Rocket");
		this.taserBulletID = this.bulletSprite.GetSpriteIdByName("TaserBullet");
		this.shrinkerID = this.bulletSprite.GetSpriteIdByName("ShrinkerBullet");
		this.freezeRayID = this.bulletSprite.GetSpriteIdByName("FreezeRayBullet");
		this.laserID = this.bulletSprite.GetSpriteIdByName("LaserBullet");
		this.zombieSpitID = this.bulletSprite.GetSpriteIdByName("ZombieSpitBullet");
		this.mindControlID = this.bulletSprite.GetSpriteIdByName("MindControlBullet");
	}

	public void TempAwake()
	{
		if (!this.gc.loadComplete)
		{
			this.doTempAwake = true;
			this.go.SetActive(true);
			base.StartCoroutine(this.TempAwake2());
		}
	}

	private IEnumerator TempAwake2()
	{
		yield return null;
		this.go.SetActive(false);
		this.doTempAwake = false;
		yield break;
	}

	public void DoEnable()
	{
		if (this.doTempAwake)
		{
			return;
		}
		if (!this.gc.activePooling)
		{
			try
			{
				this.bulletHitboxColliderReal.enabled = true;
				this.bulletColliderReal.enabled = true;
			}
			catch
			{
			}
			GameController gc = this.gc;
			int bulletCount = gc.bulletCount;
			gc.bulletCount = bulletCount + 1;
			this.bulletID = bulletCount;
			this.gc.bulletDic.Add(this.bulletID, this);
			this.gc.bulletList.Add(this);
		}
		this.bulletHitboxScript.objectList.Clear();
		this.agent = null;
		this.explosionOwner = null;
		this.objectReal = null;
		this.item = null;
		this.cameFromCollider = null;
		this.bulletNetID = -1;
		this.belongsToUID = 0;
		this.damage = 0;
		this.damageMod = 0;
		this.speed = 0;
		this.bulletType = bulletStatus.None;
		this.exploding = false;
		this.timeSinceLaunch = 0f;
		this.bulletFireStopped = false;
		this.cameFromWeapon = "";
		this.gun = null;
		this.timeToDamage = 100f;
		this.timeToSendAimPoint = 100f;
		this.fireParticlesStopped = false;
		this.statusEffect = "";
		this.particleStoppingPoint = Vector3.zero;
		this.myParticleScale = 1f;
		this.doingFakeHit = false;
		this.fakeDestroyed = false;
		this.playedBulletHitEffect = false;
		this.mustExplode = false;
		this.explosionFromNonLocalPlayer = false;
		this.rogueVisionSeen = false;
		this.rogueVisionInvisible = false;
		this.silenced = false;
		this.rubber = false;
		this.destroying = false;
		this.needsOnTriggerStay = false;
		this.didSetParticleStoppingPoint = false;
		this.moreAccuracy = 0;
		this.alteredSpeed = false;
		this.bulletsSpent = 0;
	}

	private void OnDisable()
	{
		bool flag = this.doTempAwake;
	}

	private void Start()
	{
	}

	public override void FakeSetActive()
	{
		base.FakeSetActive();
		try
		{
			this.bulletHitboxColliderReal.enabled = true;
			this.bulletColliderReal.enabled = true;
		}
		catch
		{
		}
		GameController gc = this.gc;
		int bulletCount = gc.bulletCount;
		gc.bulletCount = bulletCount + 1;
		this.bulletID = bulletCount;
		this.gc.bulletDic.Add(this.bulletID, this);
		this.gc.bulletList.Add(this);
		this.DoEnable();
	}

	public override void FakeSetInactive()
	{
		base.FakeSetInactive();
		this.OnDisable();
	}

	public Vector2 FindStoppingPoint()
	{
		Vector2 vector = Vector2.zero;
		if ((!this.agent.localPlayer || this.agent.outOfControl) && !this.agent.objectAgent)
		{
			if (this.agent.outOfControl && this.agent.isPlayer != 0)
			{
				vector = this.agent.opponent.tr.position - this.agent.tr.position;
			}
			else if (this.agent.isPlayer != 0)
			{
				vector = this.agent.gun.holdAttackAimPoint - this.agent.tr.position;
			}
			else if (this.agent.oma.mindControlled)
			{
				this.movement.RotateToAngleTransform(this.agent.tr.eulerAngles.z - 90f);
				this.dirHelper.localPosition = new Vector3(0f, 0.32f, 0f);
				vector = this.dirHelper.position - this.agent.tr.position;
			}
			else if (this.gc.serverPlayer)
			{
				vector = this.agent.opponent.tr.position - this.agent.tr.position;
			}
			else
			{
				vector = this.agent.melee.attackObject.tr.position - this.agent.tr.position;
			}
		}
		else if (this.agent.controllerType == "Keyboard")
		{
			if (this.gc.sessionDataBig.trackpadMode)
			{
				this.movement.RotateToAngleTransform(this.agent.tr.eulerAngles.z - 90f);
				this.dirHelper.localPosition = new Vector3(0f, 0.32f, 0f);
				vector = this.dirHelper.position - this.agent.tr.position;
			}
			else
			{
				vector = this.agent.agentCamera.actualCamera.ScreenCamera.ScreenToWorldPoint(Input.mousePosition) - this.agent.tr.position;
			}
		}
		else if (this.agent.target.AttackTowardTarget())
		{
			vector = this.agent.target.tr.position - this.agent.tr.position;
		}
		else
		{
			this.tr.rotation = Quaternion.Euler(0f, 0f, this.agent.gun.FindWeaponAngleGamepad() - 90f);
			this.dirHelper.localPosition = new Vector3(0f, 0.32f, 0f);
			vector = this.dirHelper.position - this.agent.tr.position;
		}
		int num = Physics2D.RaycastNonAlloc(this.agent.tr.position, vector.normalized, this.hitsAlloc, 13.44f, this.myLayerMask);
		float num2 = 13.44f;
		Vector2 vector2 = Vector2.zero;
		this.stoppingPointObject = null;
		Window window = null;
		for (int i = 0; i < num; i++)
		{
			RaycastHit2D raycastHit2D = this.hitsAlloc[i];
			bool flag = true;
			if (this.gc.serverPlayer && !this.agent.localPlayer && this.agent.isPlayer != 0)
			{
				flag = false;
			}
			if (raycastHit2D.collider.CompareTag("Wall"))
			{
				if (Vector2.Distance(this.agent.tr.position, raycastHit2D.collider.transform.position) < num2)
				{
					num2 = raycastHit2D.distance;
					vector2 = raycastHit2D.collider.transform.position;
					this.stoppingPointObject = null;
				}
			}
			else if (raycastHit2D.collider.CompareTag("ObjectRealSprite"))
			{
				bool flag2 = true;
				ObjectReal objectReal = null;
				if (raycastHit2D.collider.name.Contains("ExtraSprite"))
				{
					this.objectReal = raycastHit2D.collider.transform.parent.transform.parent.GetComponent<ObjectReal>();
				}
				else
				{
					objectReal = raycastHit2D.collider.transform.parent.GetComponent<ObjectReal>();
				}
				if (!this.gc.serverPlayer && !this.agent.localPlayer)
				{
					flag = false;
				}
				if (objectReal.bulletsCanPass)
				{
					flag2 = false;
					if (objectReal.isWindow)
					{
						if (this.bulletType == bulletStatus.GhostBlaster)
						{
							Window window2 = (Window)objectReal;
							if (!window2.hitWindowOnce && !window2.destroyed)
							{
								flag2 = true;
							}
						}
						else
						{
							Window window3 = (Window)objectReal;
							if (!window3.hitWindowOnce)
							{
								window = window3;
								flag2 = true;
							}
						}
					}
				}
				else if (this.bulletType == bulletStatus.GhostBlaster && (objectReal.isDoor || objectReal.isWindow) && objectReal.destroyed)
				{
					flag2 = false;
				}
				if (flag2 && Vector2.Distance(this.agent.tr.position, raycastHit2D.collider.transform.position) < num2)
				{
					num2 = raycastHit2D.distance;
					vector2 = raycastHit2D.collider.transform.position;
					this.stoppingPointObject = objectReal;
				}
			}
			else if (raycastHit2D.collider.CompareTag("AgentSprite") && raycastHit2D.collider.gameObject != this.agent.agentSpriteTransform.gameObject)
			{
				GameObject go = raycastHit2D.collider.GetComponent<AgentColliderBox>().objectSprite.go;
				Agent agent = go.GetComponent<ObjectSprite>().agent;
				if (this.gc.multiplayerMode)
				{
					if (this.gc.serverPlayer && this.agent.localPlayer && agent.isPlayer > 0 && !agent.localPlayer && agent != this.agent)
					{
						flag = false;
					}
					if (this.gc.serverPlayer && this.agent.isPlayer == 0 && agent.isPlayer > 0 && !agent.localPlayer && agent != this.agent)
					{
						flag = false;
					}
					if (!this.gc.serverPlayer && this.agent.isPlayer == 0 && !agent.localPlayer && agent != this.agent)
					{
						flag = false;
					}
					if (!this.gc.serverPlayer && this.agent.isPlayer > 0 && !this.agent.localPlayer && !agent.localPlayer && agent != this.agent)
					{
						flag = false;
					}
					if (!this.gc.serverPlayer && this.agent.localPlayer && agent.isPlayer > 0 && !agent.localPlayer && agent != this.agent)
					{
						flag = false;
					}
					if (!this.gc.serverPlayer && this.agent.isPlayer != 0 && !this.agent.localPlayer && agent.isPlayer != 0 && !agent.localPlayer && agent != this.agent)
					{
						flag = false;
					}
				}
				if ((!agent.bulletsCanPass || agent.ghost) && agent != this.agent && agent.DontHitAlignedCheck(this.agent) && Vector2.Distance(this.agent.tr.position, go.transform.position) < num2)
				{
					num2 = raycastHit2D.distance;
					vector2 = go.transform.position;
					this.stoppingPointObject = go.GetComponent<ObjectSprite>().playFieldObject;
				}
			}
			if (!flag)
			{
				this.stoppingPointObject = null;
			}
		}
		if (window == this.stoppingPointObject && window != null)
		{
			window.hitWindowOnce = true;
			this.RayHit(window);
		}
		this.stoppingPointDistance = num2;
		return vector2;
	}

	public Vector2 FindParticleStoppingPoint()
	{
		Vector2 vector = Vector2.zero;
		if (this.agent == null)
		{
			if (this.objectReal != null)
			{
				string text = this.objectReal.direction;
				if (text != null)
				{
					uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
					if (num <= 1778557231U)
					{
						if (num <= 937851900U)
						{
							if (num != 702965234U)
							{
								if (num == 937851900U)
								{
									if (text == "NE")
									{
										this.tr.rotation = Quaternion.Euler(0f, 0f, 315f);
									}
								}
							}
							else if (text == "NW")
							{
								this.tr.rotation = Quaternion.Euler(0f, 0f, 45f);
							}
						}
						else if (num != 1543670565U)
						{
							if (num == 1778557231U)
							{
								if (text == "SW")
								{
									this.tr.rotation = Quaternion.Euler(0f, 0f, 135f);
								}
							}
						}
						else if (text == "SE")
						{
							this.tr.rotation = Quaternion.Euler(0f, 0f, 225f);
						}
					}
					else if (num <= 3406561745U)
					{
						if (num != 3222007936U)
						{
							if (num == 3406561745U)
							{
								if (text == "N")
								{
									this.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
								}
							}
						}
						else if (text == "E")
						{
							this.tr.rotation = Quaternion.Euler(0f, 0f, 270f);
						}
					}
					else if (num != 3524005078U)
					{
						if (num == 3591115554U)
						{
							if (text == "S")
							{
								this.tr.rotation = Quaternion.Euler(0f, 0f, 180f);
							}
						}
					}
					else if (text == "W")
					{
						this.tr.rotation = Quaternion.Euler(0f, 0f, 90f);
					}
				}
				this.dirHelper.localPosition = new Vector3(0f, 0.32f, 0f);
				vector = this.dirHelper.position - this.tr.position;
				this.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
			}
		}
		else if ((!this.agent.localPlayer || this.agent.outOfControl) && !this.agent.objectAgent)
		{
			if (this.agent.outOfControl && this.agent.isPlayer != 0)
			{
				vector = this.agent.opponent.tr.position - this.agent.tr.position;
			}
			else if (this.agent.isPlayer != 0)
			{
				vector = this.agent.gun.holdAttackAimPoint - this.agent.tr.position;
			}
			else if (this.agent.oma.mindControlled)
			{
				this.movement.RotateToAngleTransform(this.agent.tr.eulerAngles.z - 90f);
				this.dirHelper.localPosition = new Vector3(0f, 0.32f, 0f);
				vector = this.dirHelper.position - this.agent.tr.position;
			}
			else if (this.gc.serverPlayer)
			{
				vector = this.agent.opponent.tr.position - this.agent.tr.position;
			}
			else
			{
				vector = this.agent.gun.holdAttackAimPoint - this.agent.tr.position;
			}
		}
		else if (this.agent.controllerType == "Keyboard")
		{
			if (this.gc.sessionDataBig.trackpadMode)
			{
				this.movement.RotateToAngleTransform(this.agent.tr.eulerAngles.z - 90f);
				this.dirHelper.localPosition = new Vector3(0f, 0.32f, 0f);
				vector = this.dirHelper.position - this.agent.tr.position;
			}
			else
			{
				vector = this.agent.agentCamera.actualCamera.ScreenCamera.ScreenToWorldPoint(Input.mousePosition) - this.agent.tr.position;
			}
		}
		else
		{
			if (this.agent.isPlayer > 0 && !this.agent.outOfControl && this.agent.localPlayer)
			{
				if (this.agent.target.AttackTowardTarget())
				{
					vector = this.agent.target.tr.position - this.agent.tr.position;
				}
				else
				{
					this.tr.rotation = Quaternion.Euler(0f, 0f, this.agent.gun.FindWeaponAngleGamepad() - 90f);
					this.dirHelper.localPosition = new Vector3(0f, 0.32f, 0f);
					vector = this.dirHelper.position - this.agent.tr.position;
				}
			}
			else if ((this.agent.isPlayer <= 0 || this.agent.outOfControl || this.agent.localPlayer) && !this.gc.serverPlayer)
			{
				bool localPlayer = this.agent.localPlayer;
			}
			if (this.agent.objectAgent)
			{
				string text = this.agent.assignedObjectReal.direction;
				if (text != null)
				{
					uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
					if (num <= 1778557231U)
					{
						if (num <= 937851900U)
						{
							if (num != 702965234U)
							{
								if (num == 937851900U)
								{
									if (text == "NE")
									{
										this.tr.rotation = Quaternion.Euler(0f, 0f, 315f);
									}
								}
							}
							else if (text == "NW")
							{
								this.tr.rotation = Quaternion.Euler(0f, 0f, 45f);
							}
						}
						else if (num != 1543670565U)
						{
							if (num == 1778557231U)
							{
								if (text == "SW")
								{
									this.tr.rotation = Quaternion.Euler(0f, 0f, 135f);
								}
							}
						}
						else if (text == "SE")
						{
							this.tr.rotation = Quaternion.Euler(0f, 0f, 225f);
						}
					}
					else if (num <= 3406561745U)
					{
						if (num != 3222007936U)
						{
							if (num == 3406561745U)
							{
								if (text == "N")
								{
									this.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
								}
							}
						}
						else if (text == "E")
						{
							this.tr.rotation = Quaternion.Euler(0f, 0f, 270f);
						}
					}
					else if (num != 3524005078U)
					{
						if (num == 3591115554U)
						{
							if (text == "S")
							{
								this.tr.rotation = Quaternion.Euler(0f, 0f, 180f);
							}
						}
					}
					else if (text == "W")
					{
						this.tr.rotation = Quaternion.Euler(0f, 0f, 90f);
					}
				}
				this.dirHelper.localPosition = new Vector3(0f, 0.32f, 0f);
				vector = this.dirHelper.position - this.tr.position;
				this.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
			}
		}
		int num2 = 0;
		Vector2 vector2 = Vector2.zero;
		if (this.agent != null)
		{
			vector2 = this.agent.tr.position;
			num2 = Physics2D.RaycastNonAlloc(vector2, vector.normalized, this.hitsAlloc, 13.44f, this.myLayerMask);
		}
		else if (this.objectReal != null)
		{
			vector2 = this.objectReal.tr.position;
			num2 = Physics2D.RaycastNonAlloc(vector2, vector.normalized, this.hitsAlloc, 13.44f, this.myLayerMask);
		}
		float num3 = 13.44f;
		Vector2 vector3 = Vector2.zero;
		this.stoppingPointObject = null;
		Window window = null;
		for (int i = 0; i < num2; i++)
		{
			RaycastHit2D raycastHit2D = this.hitsAlloc[i];
			if (raycastHit2D.collider.CompareTag("Wall"))
			{
				if (Vector2.Distance(vector2, raycastHit2D.collider.transform.position) < num3)
				{
					num3 = raycastHit2D.distance;
					vector3 = raycastHit2D.collider.transform.position;
					this.stoppingPointObject = null;
				}
			}
			else if (raycastHit2D.collider.CompareTag("ObjectRealSprite"))
			{
				bool flag = true;
				ObjectReal objectReal = null;
				if (raycastHit2D.collider.name.Contains("ExtraSprite"))
				{
					this.objectReal = raycastHit2D.collider.transform.parent.transform.parent.GetComponent<ObjectReal>();
				}
				else
				{
					objectReal = raycastHit2D.collider.transform.parent.GetComponent<ObjectReal>();
				}
				if (this.objectReal == objectReal)
				{
					flag = false;
				}
				if (this.bulletType == bulletStatus.FireExtinguisher || this.bulletType == bulletStatus.Water || this.bulletType == bulletStatus.Water2)
				{
					flag = false;
				}
				if (objectReal.bulletsCanPass)
				{
					flag = false;
					if (objectReal.isWindow)
					{
						if (this.bulletType == bulletStatus.LeafBlower || this.bulletType == bulletStatus.FireExtinguisher || this.bulletType == bulletStatus.ResearchGun || this.bulletType == bulletStatus.Water || this.bulletType == bulletStatus.Water2)
						{
							flag = true;
						}
						else
						{
							Window window2 = (Window)objectReal;
							if (!window2.hitWindowOnce)
							{
								window = window2;
								flag = true;
							}
						}
					}
				}
				else if ((objectReal.isDoor || objectReal.isWindow) && (this.bulletType == bulletStatus.Fire || this.bulletType == bulletStatus.LeafBlower || this.bulletType == bulletStatus.FireExtinguisher || this.bulletType == bulletStatus.ResearchGun || this.bulletType == bulletStatus.Water || this.bulletType == bulletStatus.Water2) && objectReal.destroyed)
				{
					flag = false;
				}
				if (flag && Vector2.Distance(vector2, raycastHit2D.collider.transform.position) < num3)
				{
					num3 = raycastHit2D.distance;
					vector3 = raycastHit2D.collider.transform.position;
					this.stoppingPointObject = objectReal;
				}
			}
		}
		if (window == this.stoppingPointObject && window != null)
		{
			window.hitWindowOnce = true;
			this.RayHit(window);
		}
		this.stoppingPointDistance = num3;
		if (vector3 == Vector2.zero)
		{
			vector3 = -Vector2.one;
		}
		return vector3;
	}

	public void SetupBullet()
	{
		switch (this.bulletType)
		{
		case bulletStatus.Normal:
			this.meshRenderer.enabled = true;
			this.damage = 5;
			this.speed = 17;
			return;
		case bulletStatus.Shotgun:
			this.meshRenderer.enabled = true;
			this.damage = 5;
			this.speed = 17;
			return;
		case bulletStatus.Fire:
			if (this.objectReal != null)
			{
				this.damage = 2;
			}
			else
			{
				this.damage = 4;
			}
			this.speed = 10;
			if (this.objectReal != null)
			{
				if (this.objectReal.particleStoppingPoint != Vector3.zero)
				{
					this.particleStoppingPoint = this.objectReal.particleStoppingPoint;
					return;
				}
				if (this.didSetParticleStoppingPoint)
				{
					break;
				}
				if (this.gc.serverPlayer)
				{
					this.objectReal.particleStoppingPoint = this.FindParticleStoppingPoint();
					this.objectReal.GetComponent<FireSpewer>().StartSetupDanger();
					try
					{
						if (this.gc.multiplayerMode && this.objectReal.objectName == "FireSpewer")
						{
							this.objectReal.GetComponent<FireSpewer>().particleStoppingPointFireSpewer = this.objectReal.particleStoppingPoint;
						}
					}
					catch
					{
						Debug.LogError("FireSpewer ParticleStoppingPoint Error");
					}
					this.particleStoppingPoint = this.objectReal.particleStoppingPoint;
					this.didSetParticleStoppingPoint = true;
					return;
				}
				if (!(this.objectReal.objectName == "FireSpewer"))
				{
					break;
				}
				try
				{
					if (this.objectReal.GetComponent<FireSpewer>().particleStoppingPointFireSpewer != Vector3.zero)
					{
						this.objectReal.particleStoppingPoint = this.objectReal.GetComponent<FireSpewer>().particleStoppingPointFireSpewer;
						this.particleStoppingPoint = this.objectReal.particleStoppingPoint;
					}
					else
					{
						this.particleStoppingPoint = this.FindParticleStoppingPoint();
						this.objectReal.GetComponent<FireSpewer>().StartSetupDanger();
					}
					this.didSetParticleStoppingPoint = true;
					break;
				}
				catch
				{
					Debug.LogError("FireSpewer ParticleStoppingPoint Error");
					break;
				}
			}
			this.particleStoppingPoint = this.FindParticleStoppingPoint();
			return;
		case bulletStatus.Fireball:
			this.bulletSprite.SetSprite(this.clearBulletSpriteID);
			this.damage = 10;
			this.speed = 10;
			return;
		case bulletStatus.GhostBlaster:
			this.bulletSprite.SetSprite(this.clearBulletSpriteID);
			this.damage = 3;
			this.speed = 0;
			return;
		case bulletStatus.Rocket:
			this.bulletSprite.SetSprite(this.rocketSpriteID);
			this.meshRenderer.enabled = true;
			this.damage = 0;
			this.speed = 10;
			return;
		case bulletStatus.Tranquilizer:
			this.bulletSprite.SetSprite(this.tranquilizerSpriteID);
			this.meshRenderer.enabled = true;
			this.damage = 0;
			this.speed = 17;
			return;
		case bulletStatus.Taser:
			this.bulletSprite.SetSprite(this.taserBulletID);
			this.meshRenderer.enabled = true;
			this.damage = 0;
			this.speed = 17;
			return;
		case bulletStatus.Dart:
			this.bulletSprite.SetSprite(this.tranquilizerSpriteID);
			this.meshRenderer.enabled = true;
			this.damage = 0;
			this.speed = 17;
			return;
		case bulletStatus.Shrink:
			this.bulletSprite.SetSprite(this.shrinkerID);
			this.meshRenderer.enabled = true;
			this.damage = 0;
			this.speed = 10;
			return;
		case bulletStatus.FreezeRay:
			this.bulletSprite.SetSprite(this.freezeRayID);
			this.meshRenderer.enabled = true;
			this.damage = 0;
			this.speed = 10;
			return;
		case bulletStatus.Water:
			this.damage = 3;
			this.speed = 10;
			if (this.objectReal != null)
			{
				if (this.objectReal.particleStoppingPoint != Vector3.zero)
				{
					this.particleStoppingPoint = this.objectReal.particleStoppingPoint;
					return;
				}
				if (this.didSetParticleStoppingPoint)
				{
					break;
				}
				if (this.gc.serverPlayer)
				{
					this.objectReal.particleStoppingPoint = this.FindParticleStoppingPoint();
					try
					{
						if (this.gc.multiplayerMode && this.objectReal.objectName == "FireHydrant")
						{
							this.objectReal.GetComponent<FireHydrant>().particleStoppingPointFireHydrant = this.objectReal.particleStoppingPoint;
						}
					}
					catch
					{
						Debug.LogError("FireHydrant ParticleStoppingPoint Error");
					}
					this.particleStoppingPoint = this.objectReal.particleStoppingPoint;
					this.objectReal.GetComponent<FireHydrant>().StartSetupDanger();
					this.didSetParticleStoppingPoint = true;
					return;
				}
				if (!(this.objectReal.objectName == "FireHydrant"))
				{
					break;
				}
				try
				{
					if (this.objectReal.GetComponent<FireHydrant>().particleStoppingPointFireHydrant != Vector3.zero)
					{
						this.objectReal.particleStoppingPoint = this.objectReal.GetComponent<FireHydrant>().particleStoppingPointFireHydrant;
						this.particleStoppingPoint = this.objectReal.particleStoppingPoint;
					}
					else
					{
						this.particleStoppingPoint = this.FindParticleStoppingPoint();
						this.objectReal.GetComponent<FireHydrant>().StartSetupDanger();
					}
					this.didSetParticleStoppingPoint = true;
					break;
				}
				catch
				{
					Debug.LogError("FireHydrant ParticleStoppingPoint Error");
					break;
				}
			}
			this.particleStoppingPoint = this.FindParticleStoppingPoint();
			return;
		case bulletStatus.Water2:
			this.damage = 3;
			this.speed = 10;
			this.particleStoppingPoint = this.FindParticleStoppingPoint();
			return;
		case bulletStatus.WaterPistol:
			this.bulletSprite.SetSprite(this.tranquilizerSpriteID);
			this.meshRenderer.enabled = true;
			this.damage = 0;
			this.speed = 17;
			return;
		case bulletStatus.LeafBlower:
			this.damage = 0;
			this.speed = 17;
			return;
		case bulletStatus.ZombieSpit:
			this.bulletSprite.SetSprite(this.zombieSpitID);
			this.meshRenderer.enabled = true;
			this.damage = 10;
			this.speed = 17;
			return;
		case bulletStatus.FireExtinguisher:
			this.damage = 0;
			this.speed = 10;
			this.particleStoppingPoint = this.FindParticleStoppingPoint();
			return;
		case bulletStatus.ResearchGun:
			this.damage = 0;
			this.speed = 17;
			return;
		case bulletStatus.Revolver:
			this.meshRenderer.enabled = true;
			this.damage = 16;
			this.speed = 25;
			return;
		case bulletStatus.MindControl:
			this.bulletSprite.SetSprite(this.mindControlID);
			this.meshRenderer.enabled = true;
			this.damage = 0;
			this.speed = 17;
			break;
		case bulletStatus.Laser:
		{
			this.bulletSprite.SetSprite(this.laserID);
			this.meshRenderer.enabled = true;
			bool flag = false;
			if (this.agent != null && (this.agent.statusEffects.hasTrait("LaserMorePowerful") || this.agent.oma.superSpecialAbility))
			{
				flag = true;
			}
			if (flag)
			{
				this.damage = 6;
			}
			else
			{
				this.damage = 4;
			}
			this.speed = 20;
			return;
		}
		default:
			return;
		}
	}

	private void travelForward()
	{
		switch (this.bulletType)
		{
		case bulletStatus.Normal:
			this.movement.MoveForwardAtSpeed(this.speed);
			return;
		case bulletStatus.Shotgun:
			this.movement.MoveForwardAtSpeed(this.speed);
			return;
		case bulletStatus.Fire:
			this.movement.MoveForwardAtSpeed(this.speed);
			if (!this.fireParticlesStopped)
			{
				this.dirHelper.localPosition = new Vector3(0f, 0.64f, 0f);
				bool flag = false;
				if (Vector2.Distance(this.tr.position, this.particleStoppingPoint) < 1.28f)
				{
					flag = true;
				}
				if (flag)
				{
					this.particles.GetComponent<ParticleSystem>().Stop();
					this.particles.transform.SetParent(this.gc.particleEffectsNest.transform);
					this.particles.transform.localScale = new Vector3(this.myParticleScale, this.myParticleScale, this.myParticleScale);
					this.fireParticlesStopped = true;
					base.StartCoroutine(this.StopBulletInTime(0.125f));
					return;
				}
			}
			break;
		case bulletStatus.Fireball:
			this.movement.MoveForwardAtSpeed(this.speed);
			if (!this.fireParticlesStopped)
			{
				this.dirHelper.localPosition = new Vector3(0f, 0.64f, 0f);
				bool flag2 = false;
				if (Vector2.Distance(this.tr.position, this.particleStoppingPoint) < 1.28f)
				{
					flag2 = true;
				}
				if (flag2)
				{
					this.particles.GetComponent<ParticleSystem>().Stop();
					this.particles.transform.SetParent(this.gc.particleEffectsNest.transform);
					this.particles.transform.localScale = new Vector3(this.myParticleScale, this.myParticleScale, this.myParticleScale);
					this.fireParticlesStopped = true;
					base.StartCoroutine(this.StopBulletInTime(0.125f));
					return;
				}
			}
			break;
		case bulletStatus.GhostBlaster:
			break;
		case bulletStatus.Rocket:
			this.movement.MoveForwardAtSpeed(this.speed);
			return;
		case bulletStatus.Tranquilizer:
			this.movement.MoveForwardAtSpeed(this.speed);
			return;
		case bulletStatus.Taser:
			this.movement.MoveForwardAtSpeed(this.speed);
			return;
		case bulletStatus.Dart:
			this.movement.MoveForwardAtSpeed(this.speed);
			return;
		case bulletStatus.Shrink:
			this.movement.MoveForwardAtSpeed(this.speed);
			return;
		case bulletStatus.FreezeRay:
			this.movement.MoveForwardAtSpeed(this.speed);
			return;
		case bulletStatus.Water:
			this.movement.MoveForwardAtSpeed(this.speed);
			if (!this.fireParticlesStopped)
			{
				this.dirHelper.localPosition = new Vector3(0f, 0.64f, 0f);
				bool flag3 = false;
				if (Vector2.Distance(this.tr.position, this.particleStoppingPoint) < 1.28f)
				{
					flag3 = true;
				}
				if (flag3)
				{
					this.particles.GetComponent<ParticleSystem>().Stop();
					this.particles.transform.SetParent(this.gc.particleEffectsNest.transform);
					this.particles.transform.localScale = new Vector3(this.myParticleScale, this.myParticleScale, this.myParticleScale);
					this.fireParticlesStopped = true;
					base.StartCoroutine(this.StopBulletInTime(0.125f));
					return;
				}
			}
			break;
		case bulletStatus.Water2:
			this.movement.MoveForwardAtSpeed(this.speed);
			if (!this.fireParticlesStopped)
			{
				this.dirHelper.localPosition = new Vector3(0f, 0.64f, 0f);
				bool flag4 = false;
				if (Vector2.Distance(this.tr.position, this.particleStoppingPoint) < 1.28f)
				{
					flag4 = true;
				}
				if (flag4)
				{
					this.particles.GetComponent<ParticleSystem>().Stop();
					this.particles.transform.SetParent(this.gc.particleEffectsNest.transform);
					this.particles.transform.localScale = new Vector3(this.myParticleScale, this.myParticleScale, this.myParticleScale);
					this.fireParticlesStopped = true;
					base.StartCoroutine(this.StopBulletInTime(0.125f));
					return;
				}
			}
			break;
		case bulletStatus.WaterPistol:
			this.movement.MoveForwardAtSpeed(this.speed);
			return;
		case bulletStatus.LeafBlower:
			this.movement.MoveForwardAtSpeed(this.speed);
			if (!this.fireParticlesStopped)
			{
				this.dirHelper.localPosition = new Vector3(0f, 0.64f, 0f);
				bool flag5 = false;
				if (Vector2.Distance(this.tr.position, this.particleStoppingPoint) < 1.28f)
				{
					flag5 = true;
				}
				if (flag5)
				{
					this.particles.GetComponent<ParticleSystem>().Stop();
					this.particles.transform.SetParent(this.gc.particleEffectsNest.transform);
					this.particles.transform.localScale = new Vector3(this.myParticleScale, this.myParticleScale, this.myParticleScale);
					this.fireParticlesStopped = true;
					base.StartCoroutine(this.StopBulletInTime(0.125f));
					return;
				}
			}
			break;
		case bulletStatus.ZombieSpit:
			this.movement.MoveForwardAtSpeed(this.speed);
			return;
		case bulletStatus.FireExtinguisher:
			this.movement.MoveForwardAtSpeed(this.speed);
			if (!this.fireParticlesStopped)
			{
				this.dirHelper.localPosition = new Vector3(0f, 0.64f, 0f);
				bool flag6 = false;
				if (Vector2.Distance(this.tr.position, this.particleStoppingPoint) < 1.28f)
				{
					flag6 = true;
				}
				if (flag6)
				{
					this.particles.GetComponent<ParticleSystem>().Stop();
					this.particles.transform.SetParent(this.gc.particleEffectsNest.transform);
					this.particles.transform.localScale = new Vector3(this.myParticleScale, this.myParticleScale, this.myParticleScale);
					this.fireParticlesStopped = true;
					base.StartCoroutine(this.StopBulletInTime(0.125f));
					return;
				}
			}
			break;
		case bulletStatus.ResearchGun:
			this.movement.MoveForwardAtSpeed(this.speed);
			if (!this.fireParticlesStopped)
			{
				this.dirHelper.localPosition = new Vector3(0f, 0.64f, 0f);
				bool flag7 = false;
				if (Vector2.Distance(this.tr.position, this.particleStoppingPoint) < 1.28f)
				{
					flag7 = true;
				}
				if (flag7)
				{
					this.particles.GetComponent<ParticleSystem>().Stop();
					this.particles.transform.SetParent(this.gc.particleEffectsNest.transform);
					this.particles.transform.localScale = new Vector3(this.myParticleScale, this.myParticleScale, this.myParticleScale);
					this.fireParticlesStopped = true;
					base.StartCoroutine(this.StopBulletInTime(0.125f));
					return;
				}
			}
			break;
		case bulletStatus.Revolver:
			this.movement.MoveForwardAtSpeed(this.speed);
			return;
		case bulletStatus.MindControl:
			this.movement.MoveForwardAtSpeed(this.speed);
			break;
		case bulletStatus.Laser:
			this.movement.MoveForwardAtSpeed(this.speed);
			return;
		default:
			return;
		}
	}

	private IEnumerator StopBulletInTime(float stopInTime)
	{
		yield return new WaitForSeconds(stopInTime);
		this.DestroyMe();
		yield break;
	}

	public void BulletHitEffect(GameObject hitObject)
	{
		if (!this.fakeDestroyed && (hitObject.CompareTag("ObjectRealSprite") || hitObject.CompareTag("Wall") || hitObject.CompareTag("MeleeHitbox") || hitObject.CompareTag("BulletHitbox")))
		{
			ObjectReal objectReal = null;
			if (hitObject.CompareTag("ObjectRealSprite"))
			{
				if (hitObject.name.Contains("ExtraSprite"))
				{
					objectReal = hitObject.transform.parent.transform.parent.GetComponent<ObjectReal>();
				}
				else
				{
					objectReal = hitObject.GetComponent<ObjectSprite>().objectReal;
				}
			}
			GameObject gameObject = null;
			if (this.bulletType != bulletStatus.Fire && this.bulletType != bulletStatus.Water && this.bulletType != bulletStatus.Water2 && this.bulletType != bulletStatus.LeafBlower && this.bulletType != bulletStatus.ResearchGun && this.bulletType != bulletStatus.FireExtinguisher)
			{
				if (this.bulletType == bulletStatus.Normal || this.bulletType == bulletStatus.Shotgun || this.bulletType == bulletStatus.Revolver || this.bulletType == bulletStatus.Laser)
				{
					if (hitObject.CompareTag("ObjectRealSprite"))
					{
						if (objectReal.destroying || objectReal.justDamaged || this.doingFakeHit)
						{
							if (this.bulletType == bulletStatus.Laser)
							{
								gameObject = this.gc.spawnerMain.SpawnParticleEffect("BulletHitLaser", this.tr.position, this.tr.eulerAngles.z);
							}
							else
							{
								gameObject = this.gc.spawnerMain.SpawnParticleEffect("BulletHit", this.tr.position, this.tr.eulerAngles.z);
							}
							this.playedBulletHitEffect = true;
						}
						if (this.silenced)
						{
							this.gc.audioHandler.Play(objectReal, "SilencedBulletHitObject");
						}
						else if (objectReal.damagedAmount < objectReal.damageThreshold && !objectReal.damageAccumulates)
						{
							if (objectReal.noMetallicSound)
							{
								this.gc.audioHandler.Play(objectReal, "BulletHitWall");
							}
							else
							{
								this.gc.audioHandler.Play(objectReal, "BulletHitIndestructibleObject");
							}
						}
						else if (!objectReal.noDamageSound)
						{
							if (objectReal.specialDamageSound != "" && objectReal.specialDamageSound != null)
							{
								this.gc.audioHandler.Play(objectReal, objectReal.specialDamageSound);
							}
							else
							{
								this.gc.audioHandler.Play(objectReal, "BulletHitObject");
							}
						}
					}
					else
					{
						if (this.bulletType == bulletStatus.Laser)
						{
							gameObject = this.gc.spawnerMain.SpawnParticleEffect("BulletHitLaser", this.tr.position, this.tr.eulerAngles.z);
						}
						else
						{
							gameObject = this.gc.spawnerMain.SpawnParticleEffect("BulletHit", this.tr.position, this.tr.eulerAngles.z);
						}
						this.playedBulletHitEffect = true;
						if (this.silenced)
						{
							this.gc.audioHandler.Play(this, "SilencedBulletHitObject");
						}
						else
						{
							this.gc.audioHandler.Play(this, "BulletHitWall");
						}
					}
				}
				else if (this.bulletType == bulletStatus.Tranquilizer)
				{
					gameObject = this.gc.spawnerMain.SpawnParticleEffect("BulletHitTranquilizer", this.tr.position, this.tr.eulerAngles.z);
					this.gc.audioHandler.Play(this, "SilencedBulletHitObject");
				}
				else if (this.bulletType == bulletStatus.Taser)
				{
					gameObject = this.gc.spawnerMain.SpawnParticleEffect("BulletHitTaser", this.tr.position, this.tr.eulerAngles.z);
					if (this.silenced)
					{
						this.gc.audioHandler.Play(this, "SilencedBulletHitObject");
					}
					else
					{
						this.gc.audioHandler.Play(this, "BulletHitWall");
					}
				}
				else if (this.bulletType == bulletStatus.Dart)
				{
					gameObject = this.gc.spawnerMain.SpawnParticleEffect("BulletHitTranquilizer", this.tr.position, this.tr.eulerAngles.z);
					if (this.silenced)
					{
						this.gc.audioHandler.Play(this, "SilencedBulletHitObject");
					}
					else
					{
						this.gc.audioHandler.Play(this, "BulletHitWall");
					}
				}
				else if (this.bulletType == bulletStatus.Shrink)
				{
					gameObject = this.gc.spawnerMain.SpawnParticleEffect("BulletHitShrinkRay", this.tr.position, this.tr.eulerAngles.z);
					if (this.silenced)
					{
						this.gc.audioHandler.Play(this, "SilencedBulletHitObject");
					}
					else
					{
						this.gc.audioHandler.Play(this, "BulletHitWall");
					}
				}
				else if (this.bulletType == bulletStatus.FreezeRay)
				{
					gameObject = this.gc.spawnerMain.SpawnParticleEffect("BulletHitFreezeRay", this.tr.position, this.tr.eulerAngles.z);
					if (this.silenced)
					{
						this.gc.audioHandler.Play(this, "SilencedBulletHitObject");
					}
					else
					{
						this.gc.audioHandler.Play(this, "BulletHitWall");
					}
				}
				else if (this.bulletType == bulletStatus.WaterPistol)
				{
					gameObject = this.gc.spawnerMain.SpawnParticleEffect("BulletHitTranquilizer", this.tr.position, this.tr.eulerAngles.z);
					this.gc.audioHandler.Play(this, "SilencedBulletHitObject");
				}
				else if (this.bulletType == bulletStatus.Fire)
				{
					if (hitObject.CompareTag("ObjectRealSprite"))
					{
						this.gc.audioHandler.Play(objectReal, "FireHitShort");
					}
					else
					{
						this.gc.audioHandler.Play(this, "FireHitShort");
					}
				}
				else if (this.bulletType == bulletStatus.ZombieSpit)
				{
					gameObject = this.gc.spawnerMain.SpawnParticleEffect("BulletHitZombieSpit", this.tr.position, this.tr.eulerAngles.z);
					this.gc.audioHandler.Play(this, "BulletHitWall");
				}
				else if (this.bulletType == bulletStatus.MindControl)
				{
					gameObject = this.gc.spawnerMain.SpawnParticleEffect("BulletHitMindControl", this.tr.position, this.tr.eulerAngles.z);
					this.gc.audioHandler.Play(this, "BulletHitWall");
				}
			}
			if (gameObject != null && this.agent != null)
			{
				float num = 1f;
				if (!this.agent.objectAgent)
				{
					num = this.agent.sprTr.localScale.x;
				}
				if (num != 1f)
				{
					gameObject.transform.localScale = new Vector3(num, num, num);
					return;
				}
				if (this.agent.statusEffects.hasTrait("BigBullets"))
				{
					gameObject.transform.localScale = new Vector3(2f, 2f, 2f);
				}
			}
		}
	}

	public void FloorChecks()
	{
		this.floorCheckCoroutine = base.StartCoroutine(this.FloorChecks2());
	}

	private IEnumerator FloorChecks2()
	{
		if (this.bulletType != bulletStatus.Fire && this.bulletType != bulletStatus.Fireball)
		{
			yield break;
		}
		for (;;)
		{
			TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
			if (tileData.spillOil && !tileData.groundFire)
			{
				tileData.groundFire = true;
				this.gc.spawnerMain.SpawnFire(this, new Vector3((float)tileData.posX * 0.64f, (float)tileData.posY * 0.64f, 0f), true);
			}
			yield return null;
		}
	}

	public override void DestroyMe()
	{
		if (this.destroying)
		{
			return;
		}
		this.destroying = true;
		if (this.gc.activePooling)
		{
			this.meshRenderer.enabled = false;
			try
			{
				this.bulletHitboxColliderReal.enabled = false;
				this.bulletColliderReal.enabled = false;
			}
			catch
			{
			}
		}
		if ((this.bulletType == bulletStatus.Rocket || this.bulletType == bulletStatus.MindControl) && !this.exploding)
		{
			bool flag = true;
			if (!this.mustExplode)
			{
				if (this.agent != null)
				{
					if (this.gc.serverPlayer && this.agent.isPlayer != 0 && !this.agent.localPlayer)
					{
						flag = false;
					}
					else if (!this.gc.serverPlayer && !this.agent.localPlayer)
					{
						flag = false;
					}
				}
				else if (this.item != null && !this.gc.serverPlayer)
				{
					flag = false;
				}
			}
			if (flag)
			{
				this.exploding = true;
				Explosion explosion;
				if (this.bulletType == bulletStatus.MindControl)
				{
					explosion = this.gc.spawnerMain.SpawnExplosion(this, this.tr.position, "MindControl", false, -1, this.mustExplode, false, this.explosionOwner);
				}
				else
				{
					explosion = this.gc.spawnerMain.SpawnExplosion(this, this.tr.position, "Normal", false, -1, this.mustExplode, false, this.explosionOwner);
				}
				explosion.tr.eulerAngles = this.tr.eulerAngles;
				explosion.explosionHelperTr.transform.Translate(Vector3.up * -0.32f, Space.Self);
				if (this.explosionFromNonLocalPlayer)
				{
					this.gc.playerAgent.objectMult.SpawnExplosion(explosion);
				}
			}
		}
		else if (this.bulletType == bulletStatus.Water || this.bulletType == bulletStatus.Water2)
		{
			this.dirHelper.localPosition = new Vector3(0f, -0.4f, 0f);
			this.gc.tileInfo.ExpandLiquid(this.dirHelper.position, "Water", 0);
		}
		if (this.particles != null && !this.fakeDestroyed && (this.bulletType == bulletStatus.Fire || this.bulletType == bulletStatus.Water || this.bulletType == bulletStatus.Water2 || this.bulletType == bulletStatus.LeafBlower || this.bulletType == bulletStatus.ResearchGun || this.bulletType == bulletStatus.FireExtinguisher) && !this.bulletFireStopped)
		{
			this.bulletFireStopped = true;
			this.particles.GetComponent<ParticleSystem>().Stop();
			float num = this.myParticleScale;
			this.particles.transform.SetParent(this.gc.particleEffectsNest.transform);
			this.particles.transform.localScale = new Vector3(num, num, num);
		}
		if (this.floorCheckCoroutine != null)
		{
			base.StopCoroutine(this.floorCheckCoroutine);
			this.floorCheckCoroutine = null;
		}
		base.DestroyMe();
	}

	public void FakeDestroyMe()
	{
		if (this.particles != null && this.particleEffectGetsDeattached && !this.bulletFireStopped)
		{
			this.bulletFireStopped = true;
			this.particles.GetComponent<ParticleSystem>().Stop();
			float num = this.myParticleScale;
			this.particles.transform.SetParent(this.gc.particleEffectsNest.transform);
			this.particles.transform.localScale = new Vector3(num, num, num);
			if (this.lightTemp != null)
			{
				this.lightTemp.fancyLightRenderer.enabled = false;
			}
		}
		if (this.lightTemp != null)
		{
			this.lightTemp.fancyLightRenderer.enabled = false;
		}
		this.meshRenderer.enabled = false;
		try
		{
			this.tr.Find("LightTemp(Clone)").gameObject.Recycle();
		}
		catch
		{
		}
		try
		{
			this.tr.Find("LightTemp2(Clone)").gameObject.Recycle();
		}
		catch
		{
		}
		try
		{
			this.particles.GetComponent<ParticleSystem>().Stop();
			this.tr.GetComponentInChildren<ParticleEffect>().GetComponent<ParticleSystem>().Stop();
		}
		catch
		{
		}
		if (this.go.activeSelf)
		{
			base.StartCoroutine(this.FakeDestroyMe2());
		}
	}

	private IEnumerator FakeDestroyMe2()
	{
		yield return new WaitForSeconds(3f);
		base.DestroyMe();
		yield break;
	}

	public IEnumerator DestroyMeLate()
	{
		yield return new WaitForSeconds(1f);
		this.tr.GetChild(0).GetComponent<tk2dSprite>().gameObject.SetActive(false);
		base.DestroyMe();
		yield break;
	}

	private void FixedUpdate()
	{
		if (!this.fakeActive && this.gc.activePooling)
		{
			return;
		}
		this.travelForward();
	}

	public void RayHit(PlayfieldObject myObject)
	{
		if (myObject.playfieldObjectType == "ObjectReal")
		{
			bulletStatus bulletType = this.bulletType;
			return;
		}
		if (myObject.playfieldObjectType == "Agent")
		{
			Agent agent = (Agent)myObject;
			if (agent.oma.hidden)
			{
				agent.statusEffects.BecomeNotHidden();
			}
			bool flag = false;
			bool flag2 = false;
			if (agent.ghost || agent.statusEffects.hasSpecialAbility("WerewolfTransform") || agent.agentName == "WerewolfB" || agent.agentName == "Vampire" || agent.zombified || agent.underWater || agent.oma.secretWerewolf)
			{
				int num = this.damage;
				if (!this.agent.ghost)
				{
					flag = true;
					this.damage *= 2;
				}
				agent.Damage(this);
				this.damage = num;
				flag2 = true;
			}
			else if (agent.curTileData.spillWater)
			{
				this.damage = 1;
				agent.Damage(this);
				flag = true;
				flag2 = true;
			}
			else
			{
				flag = true;
			}
			if (flag)
			{
				agent.movement.KnockBackBullet(this.go, 15f, false, this);
				Relationship relationship = agent.relationships.GetRelationship(this.agent);
				if (!this.agent.invisible)
				{
					relationship.waterHitNumberOfTimes++;
				}
				if (relationship.waterHitNumberOfTimes > 10 || flag2)
				{
					agent.relationships.AddRelHate(this.agent, 5);
				}
				agent.SetJustHitByAgent(this.agent);
				agent.justHitByAgent2 = this.agent;
				agent.lastHitByAgent = this.agent;
			}
		}
	}

	public void LateUpdateBullet()
	{
		if (Time.timeScale != 0f)
		{
			bool flag = true;
			Vector2 vector = this.tr.position;
			if (this.agent != null && Vector2.Distance(this.agent.curPosition, vector) > 13f)
			{
				flag = false;
			}
			if (!this.gc.splitScreen)
			{
				if (!flag && Vector2.Distance(this.gc.cameraScript.containerTr.position, vector) > 13f)
				{
					if (this.gc.activePooling)
					{
						this.bulletSprite.SetSprite(this.bulletSprite.GetSpriteIdByName("Clear"));
					}
					base.DestroyMe();
					return;
				}
			}
			else if (!flag)
			{
				if (this.gc.coopMode)
				{
					if (Vector2.Distance(this.gc.cameraScriptS1.containerTr.position, vector) > 13f && Vector2.Distance(this.gc.cameraScriptS2.containerTr.position, vector) > 13f)
					{
						if (this.gc.activePooling)
						{
							this.bulletSprite.SetSprite(this.bulletSprite.GetSpriteIdByName("Clear"));
						}
						base.DestroyMe();
						return;
					}
				}
				else if (this.gc.fourPlayerMode && Vector2.Distance(this.gc.cameraScriptS1.containerTr.position, vector) > 13f && Vector2.Distance(this.gc.cameraScriptS2.containerTr.position, vector) > 13f && Vector2.Distance(this.gc.cameraScriptS3.containerTr.position, vector) > 13f && Vector2.Distance(this.gc.cameraScriptS4.containerTr.position, vector) > 13f)
				{
					if (this.gc.activePooling)
					{
						this.bulletSprite.SetSprite(this.bulletSprite.GetSpriteIdByName("Clear"));
					}
					base.DestroyMe();
					return;
				}
			}
			Vector3 vector2 = new Vector3(vector.x, vector.y, -2f + (vector.y - 1.28f) * 100f / 100000f);
			this.bulletSpriteTr.position = vector2;
			this.timeSinceLaunch += Time.deltaTime;
			if (this.bulletType == bulletStatus.Fire || this.bulletType == bulletStatus.Water || this.bulletType == bulletStatus.Water2 || this.bulletType == bulletStatus.LeafBlower || this.bulletType == bulletStatus.ResearchGun || this.bulletType == bulletStatus.FireExtinguisher)
			{
				float num = 0.4f;
				float num2 = 0.35f;
				if (this.bulletType == bulletStatus.ResearchGun)
				{
					num = 0.2f;
					num2 = 0.15f;
				}
				else if (this.bulletType == bulletStatus.Water2)
				{
					num = 0.6f;
					num2 = 0.55f;
				}
				if (this.timeSinceLaunch >= num2 && !this.bulletFireStopped)
				{
					this.bulletFireStopped = true;
					if (this.particles != null)
					{
						this.particles.GetComponent<ParticleSystem>().Stop();
						float num3 = this.myParticleScale;
						this.particles.transform.SetParent(this.gc.particleEffectsNest.transform);
						this.particles.transform.localScale = new Vector3(num3, num3, num3);
						return;
					}
				}
				else if (this.timeSinceLaunch >= num)
				{
					this.DestroyMe();
					return;
				}
			}
			else if (this.bulletType == bulletStatus.GhostBlaster)
			{
				try
				{
					this.tr.position = this.agent.tr.position;
					this.agent.gun.visibleTime = 4f;
					if ((!this.agent.localPlayer || this.agent.outOfControl) && !this.agent.objectAgent)
					{
						if (this.agent.isPlayer != 0 && this.agent.outOfControl)
						{
							this.movement.RotateToPositionOffsetTr(this.agent.opponent.tr.position);
						}
						else if (this.agent.isPlayer != 0)
						{
							Vector3 vector3 = this.agent.gun.holdAttackAimPoint - this.tr.position;
							vector3.Normalize();
							float num4 = Mathf.Atan2(vector3.y, vector3.x) * 57.29578f;
							Quaternion quaternion = Quaternion.Euler(0f, 0f, num4 - 90f);
							this.tr.rotation = Quaternion.Slerp(this.tr.rotation, quaternion, Time.deltaTime * 15f);
						}
						else if (this.agent.oma.mindControlled)
						{
							this.movement.RotateToAngleTransform(this.agent.tr.eulerAngles.z - 90f);
						}
						else if (this.gc.serverPlayer)
						{
							this.movement.RotateToPositionOffsetTr(this.agent.opponent.tr.position);
						}
						else
						{
							this.movement.RotateToPositionOffsetTr(this.agent.melee.attackObject.tr.position);
						}
					}
					else if (this.agent.controllerType == "Keyboard")
					{
						if (this.gc.sessionDataBig.trackpadMode)
						{
							this.movement.RotateToAngleTransform(this.agent.tr.eulerAngles.z - 90f);
						}
						else
						{
							this.movement.RotateToMouseTr(this.agent.agentCamera.actualCamera);
						}
					}
					else if (this.agent.target.AttackTowardTarget())
					{
						this.tr.rotation = Quaternion.Euler(0f, 0f, this.agent.target.transform.eulerAngles.z);
					}
					else
					{
						this.tr.rotation = Quaternion.Euler(0f, 0f, this.agent.gun.FindWeaponAngleGamepad() - 90f);
					}
					if (this.FindStoppingPoint() != Vector2.zero)
					{
						this.movement.MoveForwardTransform(this.stoppingPointDistance / 2f);
						this.tr.localScale = new Vector3(this.tr.localScale.x, this.stoppingPointDistance / 2f, this.tr.localScale.z);
						this.particles.GetComponent<ParticleSystem>().emissionRate = this.stoppingPointDistance * 150f;
						this.particles.GetComponent<ParticleSystem>().shape.length = this.stoppingPointDistance - 0.32f;
					}
					else
					{
						if ((!this.agent.localPlayer || this.agent.outOfControl) && !this.agent.objectAgent)
						{
							if (this.agent.isPlayer != 0 && this.agent.outOfControl)
							{
								this.movement.RotateToPositionOffsetTr(this.agent.opponent.tr.position);
							}
							else if (this.agent.isPlayer != 0)
							{
								Vector3 vector4 = this.agent.gun.holdAttackAimPoint - this.tr.position;
								vector4.Normalize();
								float num5 = Mathf.Atan2(vector4.y, vector4.x) * 57.29578f;
								Quaternion quaternion2 = Quaternion.Euler(0f, 0f, num5 - 90f);
								this.tr.rotation = Quaternion.Slerp(this.tr.rotation, quaternion2, Time.deltaTime * 15f);
							}
							else if (this.agent.oma.mindControlled)
							{
								this.movement.RotateToAngleTransform(this.agent.tr.eulerAngles.z - 90f);
							}
							else if (this.gc.serverPlayer)
							{
								this.movement.RotateToPositionOffsetTr(this.agent.opponent.tr.position);
							}
							else
							{
								this.movement.RotateToPositionOffsetTr(this.agent.melee.attackObject.tr.position);
							}
						}
						else if (this.agent.controllerType == "Keyboard")
						{
							if (this.gc.sessionDataBig.trackpadMode)
							{
								this.movement.RotateToAngleTransform(this.agent.tr.eulerAngles.z - 90f);
							}
							else
							{
								this.movement.RotateToMouseTr(this.agent.agentCamera.actualCamera);
							}
						}
						else if (this.agent.target.AttackTowardTarget())
						{
							this.tr.rotation = Quaternion.Euler(0f, 0f, this.agent.target.transform.eulerAngles.z);
						}
						else
						{
							this.tr.rotation = Quaternion.Euler(0f, 0f, this.agent.gun.FindWeaponAngleGamepad() - 90f);
						}
						this.movement.MoveForwardTransform(6.72f);
						this.tr.localScale = new Vector3(this.tr.localScale.x, 6.72f, this.tr.localScale.z);
						this.particles.GetComponent<ParticleSystem>().emissionRate = 2015.9999f;
						this.particles.GetComponent<ParticleSystem>().shape.length = 13.12f;
					}
					this.particles.transform.position = this.agent.tr.position;
					this.particles.transform.Translate(Vector3.forward * 0.32f, Space.Self);
					bool flag2 = false;
					this.timeToDamage += Time.deltaTime;
					if (this.timeToDamage >= 0.05f)
					{
						flag2 = true;
						this.timeToDamage = 0f;
					}
					if (this.gc.multiplayerMode && this.agent.isPlayer != 0)
					{
						this.timeToSendAimPoint += Time.deltaTime;
						if (this.timeToSendAimPoint >= 0.1f && (this.agent.isPlayer == 0 || this.agent.localPlayer) && (this.gc.serverPlayer || this.agent.isPlayer != 0))
						{
							Vector3 vector5 = Vector3.zero;
							if (this.agent.controllerType == "Keyboard")
							{
								if (this.gc.sessionDataBig.trackpadMode)
								{
									this.movement.RotateToAngleTransform(this.agent.tr.eulerAngles.z - 90f);
									this.dirHelper.localPosition = new Vector3(0f, 0.32f, 0f);
									vector5 = this.dirHelper.position;
								}
								else
								{
									vector5 = this.agent.agentCamera.actualCamera.ScreenCamera.ScreenToWorldPoint(Input.mousePosition);
								}
							}
							else if (this.agent.target.AttackTowardTarget())
							{
								vector5 = this.agent.target.tr.position;
							}
							else
							{
								this.tr.rotation = Quaternion.Euler(0f, 0f, this.agent.gun.FindWeaponAngleGamepad() - 90f);
								this.dirHelper.localPosition = new Vector3(0f, 0.32f, 0f);
								vector5 = this.dirHelper.position;
							}
							this.agent.objectMult.SendHoldAttackAimPoint(vector5);
							this.timeToSendAimPoint = 0f;
						}
					}
					if (this.timeSinceLaunch >= 0.1f && (this.agent.isPlayer == 0 || this.agent.localPlayer) && (this.gc.serverPlayer || this.agent.isPlayer != 0))
					{
						this.bulletFireStopped = true;
						this.agent.objectMult.StopHoldAttack();
						flag2 = false;
						if (this.bulletsSpent == 1 && this.agent.inventory.equippedWeapon.invItemName == "GhostBlaster" && this.agent.inventory.equippedWeapon.invItemCount > 0)
						{
							this.agent.gun.SubtractBullets(1, this.agent.inventory.equippedWeapon);
						}
						this.DestroyMe();
					}
					if (this.agent.gun.stopHoldAttack)
					{
						this.gc.audioHandler.Fade(this.agent, "GhostGibberFire");
						this.gc.audioHandler.Fade(this.agent, "GhostGibberLoop");
						this.agent.gun.stopHoldAttack = false;
						this.bulletFireStopped = true;
						this.timeSinceLaunch = 0f;
						this.timeToSendAimPoint = 0f;
						flag2 = false;
						if (this.bulletsSpent == 1 && this.agent.inventory.equippedWeapon.invItemName == "GhostBlaster" && this.agent.inventory.equippedWeapon.invItemCount > 0)
						{
							this.agent.gun.SubtractBullets(1, this.agent.inventory.equippedWeapon);
						}
						this.DestroyMe();
					}
					if (this.stoppingPointObject != null && flag2)
					{
						this.RayHit(this.stoppingPointObject);
					}
				}
				catch
				{
					Debug.LogError("Ghost Gibber Error");
					this.DestroyMe();
				}
			}
		}
	}
}
